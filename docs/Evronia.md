# Evronia: Pass 1

Branch: `feature/pass-one`

You give every line an address and build the tables of each control section.

## Your files

| File | Purpose |
|---|---|
| `Core/PassOne.cs` | The first pass |
| `Tables/SymbolTable.cs` | Symbols of one section |
| `Tables/ProgramBlockTable.cs` | One location counter per block |

Your models: `ControlSection`, `IntermediateLine`, `Symbol`, `ProgramBlock`, `PassOneResult`.

## Methods

### SymbolTable
| Method | What it must do |
|---|---|
| `TryAdd(symbol)` | False if the name exists or is not valid. |
| `TryGet(name, out symbol)` | Look up. |
| `GetAll()` | All symbols in the order defined. |
| `IsValidName` | Starts with a letter, then letters, digits or `_`. |

### ProgramBlockTable
| Method | What it must do |
|---|---|
| `Current` | The active block. |
| `Use(name)` | Switch block, creating it if new. No name means block 0. |
| `Advance(n)` | Add `n` to the current counter. |
| `Get(number)`, `GetAll()` | Read blocks. |
| `AssignStartAddresses(sectionStart)` | Set each `Length` and `StartAddress` (blocks follow each other in number order). Return the total length. |
| `FindOrCreate(name)` | Helper for `Use`. |

### PassOne
| Method | What it must do |
|---|---|
| `Run(lines, instructionSet, diagnostics)` | Loop over lines, open a new section at `CSECT`, finish the last section, set `FirstExecutableAddress`. |
| `CreateSection(name, start)` | New `ControlSection` with a new `SymbolTable`, `LiteralTable`, `ProgramBlockTable`. |
| `ProcessLine` | Define the label, handle the operation, add the `IntermediateLine`. |
| `DefineLabel` | Add the symbol at the current offset and block. Report duplicates. `START`, `CSECT` and `EQU` labels are handled by their own rules. |
| `ProcessInstruction` | Get the size, collect a literal, advance the counter. |
| `ProcessDirective` | See the table below. |
| `ProcessEqu` | `*` is the current offset (relative). Otherwise call the evaluator. |
| `ProcessExternalList` | Split `EXTDEF` / `EXTREF` names into the two lists. They are **not** added to the symbol table as definitions. |
| `GetStartAddress` | The `START` operand is **hex**. No `START` means 0. |
| `GetInstructionSize` | See below. |
| `GetDataSize` | See below. |
| `CollectLiteral` | Operand starts with `=`: `Literals.Add`. |
| `PlaceLiterals` | For each pending literal: add an `IntermediateLine` (`IsLiteral = true`, label `*`, operation = literal text), call `Place`, advance. |
| `FinishSection` | Place remaining literals, lay out blocks, relocate, resolve deferred symbols, set `Length`. |
| `RelocateSymbolsAndLines` | `final = block start + offset` for relative symbols, literals and lines. |
| `ResolveDeferredSymbols` | Evaluate the `EQU`s that had to wait, with `AddressesAreFinal = true`. |

### Sizes
| Statement | Bytes |
|---|---|
| Format 1 / 2 | 1 / 2 |
| Format 3 (`[3,4]` without `+`) | 3 |
| Format 4 (`+`) | 4. An error if the instruction has no format 4. |
| `WORD` | 3 |
| `BYTE` | length of `ConstantParser.ToBytes` |
| `RESB n` / `RESW n` | `n` / `3 * n` |
| `START END EQU BASE NOBASE LTORG USE CSECT EXTDEF EXTREF` | 0 |

### Directive notes
- `LTORG`: place literals here. `END` and `CSECT` also place what is left.
- `CSECT`: the label is the new section name, its counter starts at 0.
- `END operand`: the operand names the first instruction in the **first** section. No operand means the start address.
- `BASE`, `NOBASE`: only keep the line. Seif handles them.
- In SIC mode, report `+`, `CSECT`, `EXTDEF`, `EXTREF`, `BASE`, `NOBASE` as errors.

### Deferred EQU
`SYMBOL EQU expression` is normally computed at once. If the evaluator returns `Deferred` (it uses a symbol from another block), add the symbol with `IsResolved = false` and compute it in `ResolveDeferredSymbols`.

## You rely on
| Member | What |
|---|---|
| Engy | `SourceLine` list, opcode table, constant parser, operand parser, literal table |
| Bebo | `IExpressionEvaluator`, only for `EQU` and `RESB/RESW` with a name |

## Who relies on you
| Member | Uses |
|---|---|
| Seif | `PassOneResult`: sections, lines with addresses, symbols, literals |
| Bebo | Symbol values, block numbers, external lists |
| Aya | Lines and symbols for the listing |

## How to test alone
Engy's work is merged first. Until then, create `SourceLine` objects by hand. For the evaluator, programs without `EQU` expressions do not need it.

Check `Input/sum.asm`: the symbol table and LOC values must match `EXPECTED_OUTPUT.md`, length `002F03`.

## Done when
- [ ] LOC and symbols match for every sample program.
- [ ] Duplicate symbol and unknown instruction are reported.
- [ ] `blocks.asm`: block starts `0000`, `0010`, `0016`.
- [ ] `csect.asm`: two sections, lengths `11` and `0D` (hex).
