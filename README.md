# NAFTAL PAY

A Windows desktop demonstration of a simple fuel-service and payment flow. Users sign in, choose a fuel type, enter a quantity, watch a simulated fill, and see a QR code containing payment text.

> **Demo only:** This project does not connect to a fuel pump, payment provider, or NAFTAL service. Prices and the sign-in password are hard-coded for demonstration; the QR code is not a real payment request.

## What it does

- Shows a password sign-in screen with a show/hide password control.
- Allows three sign-in attempts. After the third incorrect attempt, sign-in is disabled for 30 seconds.
- Lets the user choose a fuel type and displays an estimated total in Algerian dinars (DA).
- Simulates filling the selected number of liters and generates a QR code when the simulation completes.
- Provides buttons to cancel, return to sign-in, or exit.

### Demo values

| Fuel type | Price per liter |
| --- | ---: |
| Super | 45.97 DA |
| GPL | 33.26 DA |
| Diesel | 44.12 DA |

**Demo password:** `123`

These values are currently defined in the application source. They are examples, not guaranteed current prices.

## How to use the application

1. Start the app and enter the demo password `123` on the login screen.
2. Select Super, GPL, or Diesel. The selected fuel's price is used for the calculation.
3. Enter the desired quantity in liters. The total is calculated as `liters × price per liter`.
4. Select **VALIDER** to start the fill simulation. The displayed quantity increases until it reaches the requested amount.
5. When the simulation finishes, the app shows a QR code containing a text description and the displayed amount. It does not process a payment.
6. Use **CANCEL** to clear the current operation, **BACK** to return to the login screen, or the exit control to close the app.

## Requirements

- Windows (the application uses Windows Forms).
- .NET 10 SDK.
- Visual Studio 2026 with the **.NET desktop development** workload, or the .NET CLI.

## Run from Visual Studio

1. Open `NAFTAL.SOLISION.slnx` in Visual Studio.
2. Allow NuGet package restore to complete.
3. Set `NAFTAL.TST` as the startup project if it is not already selected.
4. Run the project with **F5** or **Ctrl+F5**.

## Run from the command line

From the repository root, restore and run the Windows Forms project:

```powershell
dotnet restore .\NAFTAL.TST\NAFTAL.TST.csproj
dotnet run --project .\NAFTAL.TST\NAFTAL.TST.csproj
```

The project uses these NuGet packages:

- [Guna.UI2.WinForms](https://www.nuget.org/packages/Guna.UI2.WinForms) for UI controls.
- [QRCoder](https://www.nuget.org/packages/QRCoder) to create the QR code image.

## How the code is organized

- `NAFTAL.TST/Program.cs` initializes Windows Forms and opens the login form.
- `NAFTAL.TST/Form1.cs` handles password visibility, login attempts, and the temporary lockout.
- `NAFTAL.TST/Form2.cs` handles fuel selection, total calculation, fill simulation, cancel/back actions, and QR generation.
- `NAFTAL.TST/Form1.Designer.cs` and `NAFTAL.TST/Form2.Designer.cs` define the forms and their controls. These files are maintained by the Windows Forms designer.
- `NAFTAL.TST/Properties/Resources.resx` and `NAFTAL.TST/Resources/` contain UI image resources.
- `NAFTAL.TST/NAFTAL.TST.csproj` defines the .NET target and package dependencies.

## Notes and limitations

- The password is stored directly in source code and is not suitable for real authentication.
- Fuel prices are fixed in source code; there is no live price service or settings screen.
- The fill animation and QR code are local simulations. No hardware, network payment, or transaction record is involved.
- The interface mixes English and Arabic messages.
