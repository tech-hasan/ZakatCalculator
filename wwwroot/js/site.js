/* =============================================================================
   Zakat Hisab — site.js  (vanilla JavaScript, no framework)
   Three jobs:
     1. Stop users typing negative numbers.
     2. Show a LIVE preview of totals as the user types (optional convenience).
     3. Animate the figures on the result page + reveal cards on scroll.
   The authoritative calculation always happens on the server in C#.
   ============================================================================= */

(function () {
    "use strict";

    // Constants — MUST match the C# service so the preview agrees with the result.
    var GOLD_NISAB_GRAMS = 87.48;
    var SILVER_NISAB_GRAMS = 612.36;
    var GRAMS_PER_TOLA = 11.6638;
    var ZAKAT_RATE = 0.025;

    // Run once the page is ready.
    document.addEventListener("DOMContentLoaded", function () {
        preventNegatives();
        setupLivePreview();
        setupReveal();
        animateCounters();
    });

    /* ----------------------------------------------------------------------
       Helper: format a number as Bangladeshi Taka, e.g. "৳ 1,250.00"
       ---------------------------------------------------------------------- */
    function formatBdt(value) {
        if (!isFinite(value)) { value = 0; }
        return "৳ " + value.toLocaleString("en-US", {
            minimumFractionDigits: 2,
            maximumFractionDigits: 2
        });
    }

    // Safely read a numeric input by element id (returns 0 if empty/invalid).
    function num(id) {
        var el = document.getElementById(id);
        if (!el) { return 0; }
        var v = parseFloat(el.value);
        return isFinite(v) && v > 0 ? v : 0;
    }

    /* ----------------------------------------------------------------------
       1. PREVENT NEGATIVE NUMBERS
       ---------------------------------------------------------------------- */
    function preventNegatives() {
        var numberInputs = document.querySelectorAll('input[type="number"]');
        numberInputs.forEach(function (input) {
            // Show a faint "0" hint instead of a real 0 the user has to delete.
            input.setAttribute("placeholder", "0");

            // Block the minus sign and the scientific-notation "e" key.
            input.addEventListener("keydown", function (e) {
                if (e.key === "-" || e.key === "e" || e.key === "E") {
                    e.preventDefault();
                }
            });

            // FIX: stop the mouse wheel from changing the number while the user
            // scrolls the page. Removing focus lets the page scroll normally and
            // leaves the typed value untouched.
            input.addEventListener("wheel", function () {
                input.blur();
            }, { passive: true });

            // If a negative value still gets in (e.g. paste), clear it.
            input.addEventListener("input", function () {
                if (parseFloat(input.value) < 0) {
                    input.value = "";
                }
            });
        });
    }

    /* ----------------------------------------------------------------------
       2. LIVE PREVIEW of totals (only runs on the form page)
       ---------------------------------------------------------------------- */
    function setupLivePreview() {
        var form = document.getElementById("zakatForm");
        var preview = document.getElementById("livePreview");
        if (!form || !preview) { return; }

        // Recalculate whenever any field changes.
        form.addEventListener("input", updatePreview);
        form.addEventListener("change", updatePreview);

        // Clear button resets the preview too.
        var resetBtn = document.getElementById("resetBtn");
        if (resetBtn) {
            resetBtn.addEventListener("click", function () {
                // Let the native reset happen first, then refresh the numbers.
                setTimeout(updatePreview, 0);
            });
        }

        updatePreview(); // initial render
    }

    function readUnit(id) {
        var el = document.getElementById(id);
        return el && el.value === "Tola" ? GRAMS_PER_TOLA : 1;
    }

    function selectedStandard() {
        var checked = document.querySelector('input[name="SelectedNisabStandard"]:checked');
        return checked ? checked.value : "Silver";
    }

    function updatePreview() {
        // Cash
        var cash = num("CashAtHome") + num("BankBalance") +
                   num("MobileBankingBalance") + num("DigitalWalletBalance");

        // Metals (convert tola -> grams, then × price per gram)
        var goldGrams = num("GoldWeight") * readUnit("GoldWeightUnit");
        var silverGrams = num("SilverWeight") * readUnit("SilverWeightUnit");
        var goldValue = goldGrams * num("GoldPricePerGram");
        var silverValue = silverGrams * num("SilverPricePerGram");

        // Investments + business
        var investments = num("SharesValue") + num("CryptocurrencyValue") + num("OtherInvestments");
        var business = num("InventoryValue") + num("BusinessCash") + num("Receivables");

        var totalAssets = cash + goldValue + silverValue + investments + business;

        var totalLiabilities = num("ShortTermLoans") + num("CreditCardDebt") +
                               num("PendingBills") + num("OtherLiabilities");

        var netWealth = totalAssets - totalLiabilities;

        // Nisab for the chosen standard
        var useGold = selectedStandard() === "Gold";
        var nisabGrams = useGold ? GOLD_NISAB_GRAMS : SILVER_NISAB_GRAMS;
        var pricePerGram = useGold ? num("GoldPricePerGram") : num("SilverPricePerGram");
        var nisabValue = nisabGrams * pricePerGram;

        // Update the panel
        setText("pvAssets", formatBdt(totalAssets));
        setText("pvLiabilities", formatBdt(totalLiabilities));
        setText("pvNet", formatBdt(netWealth));
        setText("pvNisab", formatBdt(nisabValue));

        var status = document.getElementById("pvStatus");
        if (status) {
            if (nisabValue <= 0) {
                status.textContent = "Enter the " + (useGold ? "gold" : "silver") +
                                     " price to see your Nisab.";
                status.classList.remove("preview__status--due");
            } else if (netWealth >= nisabValue) {
                status.textContent = "Estimated Zakat: " + formatBdt(netWealth * ZAKAT_RATE);
                status.classList.add("preview__status--due");
            } else {
                status.textContent = "Below Nisab — Zakat not due on these figures.";
                status.classList.remove("preview__status--due");
            }
        }
    }

    function setText(id, text) {
        var el = document.getElementById(id);
        if (el) { el.textContent = text; }
    }

    /* ----------------------------------------------------------------------
       3a. SCROLL REVEAL — fade cards in as they enter the viewport
       ---------------------------------------------------------------------- */
    function setupReveal() {
        var items = document.querySelectorAll(".reveal");
        if (!items.length) { return; }

        // If the browser can't observe, or the user prefers reduced motion,
        // just show everything immediately.
        var reduce = window.matchMedia && window.matchMedia("(prefers-reduced-motion: reduce)").matches;
        if (!("IntersectionObserver" in window) || reduce) {
            items.forEach(function (el) { el.classList.add("is-visible"); });
            return;
        }

        var observer = new IntersectionObserver(function (entries) {
            entries.forEach(function (entry) {
                if (entry.isIntersecting) {
                    entry.target.classList.add("is-visible");
                    observer.unobserve(entry.target);
                }
            });
        }, { threshold: 0.12 });

        items.forEach(function (el) { observer.observe(el); });
    }

    /* ----------------------------------------------------------------------
       3b. COUNT-UP — animate numbers on the result page from 0 to value
       ---------------------------------------------------------------------- */
    function animateCounters() {
        if (!window.ZAKAT_ANIMATE_COUNTERS) { return; }

        var reduce = window.matchMedia && window.matchMedia("(prefers-reduced-motion: reduce)").matches;
        var targets = document.querySelectorAll("[data-count-to]");

        targets.forEach(function (el) {
            var end = parseFloat(el.getAttribute("data-count-to"));
            if (!isFinite(end)) { return; }

            if (reduce) { el.textContent = formatBdt(end); return; }

            var duration = 900;       // milliseconds
            var startTime = null;

            function step(timestamp) {
                if (startTime === null) { startTime = timestamp; }
                var progress = Math.min((timestamp - startTime) / duration, 1);
                // easeOutCubic for a pleasant slowdown near the end
                var eased = 1 - Math.pow(1 - progress, 3);
                el.textContent = formatBdt(end * eased);
                if (progress < 1) { requestAnimationFrame(step); }
            }
            requestAnimationFrame(step);
        });
    }
})();