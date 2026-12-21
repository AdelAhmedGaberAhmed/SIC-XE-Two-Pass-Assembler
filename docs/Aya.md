# Aya: Integration, Listing and Testing

Branch: `feature/integration`

You make the parts work together and prove that the result is correct.

## Your files

| File | Purpose |
|---|---|
| `Program.cs` | Console input and output (written, you may polish it) |
| `Core/Assembler.cs` | Call order (written, you maintain it) |
| `Services/FileManager.cs` | Read and write files |
| `Services/ListingGenerator.cs` | Listing and symbol table |

Your models: `AssemblyResult`, `Diagnostic`, `DiagnosticBag`.

## Methods

### FileManager (do this first, the demo needs it)
| Method | What it must do |
|---|---|
| `ReadSource(path)` | All lines, as UTF-8. If the text contains `\uFFFD`, the file was saved as ANSI: read it again as `Encoding.Latin1`. |
| `WriteLines(path, lines)` | Create the folder, then write. |
| `DeleteIfExists(path)` | Delete if there. |
| `EnsureDirectory(filePath)` | Create the parent folder. |

### ListingGenerator
| Method | What it must do |
|---|---|
| `GenerateListing(result)` | Every line of every section, in order, with any error under its line. |
| `GenerateSymbolTable(result)` | Per section: symbols, literals, and blocks. |
| `FormatHeader` | Section name and column titles. |
| `FormatLine` | LOC (4 hex digits), block number if the section has more than one block, label, operation (with `+` if extended), operand, object code. |
| `FormatObjectCode` | Upper-case hex, empty if null. |
| `FormatSymbol` | Name, address, `R` or `A`. |

Comment lines have no LOC. For LOC print `Address` when the section has one block, and `BlockOffset` when it has several.

## Integration
- Merge in the order given in the README.
- Keep `main` building at all times (`dotnet build` with 0 errors).
- When a run prints `Not implemented yet -> Member N: ...`, that is the next missing piece on the main path.

## Test list
| # | Test | Expected |
|---|---|---|
| 1 | `dotnet run -- 2 Input/sum.asm` | section 1 of `EXPECTED_OUTPUT.md` |
| 2 | `dotnet run -- 1 Input/strcpy.asm` | section 2 |
| 3 | `dotnet run -- 2 Input/strcpy.asm` | section 3 |
| 4 | `dotnet run -- 2 Input/blocks.asm` | section 4 |
| 5 | `dotnet run -- 2 Input/csect.asm` | section 5 |
| 6 | `dotnet run -- 1 Input/strcpy_with_typo.asm` | undefined symbol `SRCE`, no `output.obj` |
| 7 | `dotnet run -- 1 Input/sum.asm` | errors for XE features, no crash |
| 8 | Missing file, empty file, duplicate label, bad `BYTE` constant | clear message |

A unit test project (`dotnet new xunit`) is a good addition once the modules exist.

## You rely on
Everyone. `AssemblyResult` and `ObjectRecord.ToRecordString()` are what you print.

## Who relies on you
Everyone needs `ReadSource` to run the program end to end, so finish it on day 1.

## Done when
- [ ] Tests 1 to 8 pass.
- [ ] `output.lst`, `output.obj`, `symbols.txt` are created.
- [ ] No unhandled exception for any bad input.
- [ ] Demo and presentation prepared.
