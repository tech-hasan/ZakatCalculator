# Zakat Hisab — Zakat Calculator

A simple web app that helps you work out your yearly Zakat. You enter what you own and what you owe, pick a Nisab standard, and it tells you how much Zakat you need to pay.

Built with ASP.NET Core MVC and C#.

## What it does

- Adds up your assets: cash, gold, silver, investments, and business items.
- Subtracts your debts and bills to find your net wealth.
- Works out the Nisab (the minimum wealth that makes Zakat due) using the gold or silver standard.
- If your net wealth reaches the Nisab, it calculates Zakat at 2.5%.
- If it does not, it tells you Zakat is not due.

## Features

- Enter gold and silver weight in grams or tola.
- Live preview that updates your totals as you type.
- Choose between the Gold or Silver Nisab standard.
- Form checks your input and stops negative numbers.
- Clean, mobile-friendly design in green and white.
- All amounts shown in Bangladeshi Taka (৳).

## Built with

- C# and .NET 10
- ASP.NET Core MVC
- Bootstrap 5
- HTML, CSS, and plain JavaScript
- No database needed (the calculator does not store anything)

## How to run it

1. Install the .NET 10 SDK from https://dotnet.microsoft.com/download/dotnet/10.0
2. Download or clone this project.
3. Open the folder in a terminal and run:

```bash
dotnet run
```

4. Open the link it shows (for example `http://localhost:7012`) in your browser.

## How the calculation works

1. Total assets = cash + gold value + silver value + investments + business items
2. Net wealth = total assets − liabilities
3. Nisab value = the threshold weight × the metal price per gram
   - Gold: 87.48 grams (7.5 tola)
   - Silver: 612.36 grams (52.5 tola)
4. If net wealth is equal to or above the Nisab, Zakat = net wealth × 2.5%

## Please note

This tool gives an estimate to help you. Zakat is due on wealth you have held for one full lunar year. For your exact amount, please check with a qualified scholar.

## Author

Made by Hasanur Rahman.
