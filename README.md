# Smart Cash Disbursement App

Windows Forms application for the Smart Cash Disbursement project.

## Requirements

- Windows
- .NET 10 SDK
- Visual Studio with the .NET desktop development workload
- MariaDB server and the `smart_cash_db` database
- Arduino Uno connected over USB with the MFRC522 RFID reader
- NuGet restore for the packages declared in the project file

## Open and build

1. Clone the repository.
2. Open `SmartCashDisbursementApp.csproj` in Visual Studio.
3. Restore NuGet packages.
4. Build the solution.
5. Configure and start the MariaDB database before running the application.

The database connection currently uses the existing application configuration. Database credential/configuration hardening is intentionally outside this change set.

## RFID reader

The application listens for RFID serial lines at **9600 baud**. The default port is `COM15`.

To use another port, set the Windows environment variable `SMARTCASH_RFID_PORT` to the correct COM port (for example, `COM4`) before starting Visual Studio/the application.

Close Arduino Serial Monitor before running the application because only one process can own the serial port at a time.

The Arduino sketch should print one card UID per line. Both of these formats are accepted:

- `F7 5D D2 06`
- `Card UID: F7 5D D2 06`

The application removes the label and separators and compares the normalized hexadecimal UID with the registered UID. The login flow still requires the user's PIN; scanning a card alone does not log in.

If the serial reader cannot be opened, the application warns and leaves manual UID entry available. For deposit authorization, the same reader can fill the administrator UID field; the administrator must still enter their PIN and confirm authorization.

## Database setup status

The SQL files in `Migrations` are incremental migrations for an existing schema. They are **not** a complete database creation script. A clean database still requires the project's original baseline schema, which is not included in this repository at this time.

See [Migrations/README.md](Migrations/README.md) for the current migration inventory and prerequisite warning.

## Hardware scope

This repository change integrates RFID scanning with login and administrator deposit authorization. It does not claim that the physical cash-dispensing mechanism, bill validation, or servo sequence has been completed or hardware-tested.
