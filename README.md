# PartyCLI

PartyCLI is a Windows console application for looking up NordVPN servers. 
You can filter the results by country or protocol and reuse a previous result during the same session.

## Usage

Start `partycli.exe` and enter commands at the `>` prompt. 
Type `help` to see the available commands.
A new session starts in the `None` state. For getting server list, it must changed to `server_list` state.

## Commands

| Command | Purpose |
| --- | --- |
| `help` | List available commands. |
| `help server_list` | Show usage and examples for server searches. |
| `state` | Display the current state. |
| `state --set <name>` | Change the current state. |
| `server_list` | Fetch servers using the configured endpoint. |
| `server_list --country france` | Filter by country. |
| `server_list --protocol UDP` | Filter by protocol. |
| `server_list --local` | Read the cached result for an unfiltered request. |
| `exit` | Close the application. |

## Where to make changes

| Change | Starting point |
| --- | --- |
| Add a command | Implement command based on `BaseCommand`, then register it with dependency injection. |
| Change console formatting | Update the `IConsoleService` implementation. |
| Replace in-memory storage | Implement `IRepository` and update its registration. |
| Change the API provider | Start with `IIntegrationClientService`. Review the country and protocol ID mappings in `ListServersService` as well. |

## Possible future improvements

- CountryMapper and ProtocolMapper could be exchanged for repository or different source as it should have more choices than already mapped.
- Local cache could save data not only for requested query, but that could be used for filltered queries.
- Repository could be changed with database which not lose cached data after quiting the application.
- Local cache Timespan could be set up in appsettings.