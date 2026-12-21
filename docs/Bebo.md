# Bebo: Expressions and Object Program

Branch: `feature/expressions-records`

Two jobs: compute expressions with their relocation information, and write the H, D, R, T, M, E records.

## Your files

| File | Purpose |
|---|---|
| `Core/ExpressionEvaluator.cs` | Used by Evronia and Seif |
| `Services/ObjectProgramGenerator.cs` | Builds the records |
| `Models/ObjectRecord.cs`, `ModificationRecord.cs` | Format the records |

Your models: `ExpressionContext`, `ExpressionResult`, `RelocationTerm`, `ExpressionException`, `ObjectProgram`.

**Start with the evaluator.** Evronia and Seif need it.

## Expression evaluator

Supports `+ - * /`, parentheses, unary minus, decimal numbers, symbols, and `*` (current address).

| Method | What it must do |
|---|---|
| `Evaluate(expression, context)` | Tokenize, parse, classify. |
| `Tokenize` | `*` is one token type; the parser decides whether it means "multiply" or "here". |
| `ParseExpression`, `ParseTerm`, `ParseFactor` | Recursive descent, so precedence comes for free. |
| `ResolveSymbol` | Look in `ExternalReferences` first (value 0), then the symbol table. Not found: `ExpressionException`. |
| `Combine` | Add or subtract the values and the relocation counts. |
| `Classify` | Produce the result (rules below). |
| `TokenCursor.Peek / Next` | Walk the token list. |

### Relocation rules
Count how many relative local symbols are added minus subtracted:

| Count | External terms | Result |
|---|---|---|
| 0 | none | `Absolute`, no terms |
| 1 | none | `Relative`, one term `+SectionName` |
| 0 or 1 | some | `External`, one term per external (plus the section term if 1) |
| anything else | | error: illegal relocation |

- `*` and `/` accept only absolute values with no externals.
- `*` as "current address" counts as one relative symbol.
- A count of 2 or more is an error here. If your course expects two M records instead, change only `Classify`.
- While `AddressesAreFinal` is false, a relative symbol whose `BlockNumber` differs from `CurrentBlockNumber` gives `Deferred`.

| Expression (section PROGA) | Value | Terms |
|---|---|---|
| `ENDA-LISTA` (both local) | 4 | none |
| `ENDA-LISTA+LISTB` (LISTB external) | 4 | `+LISTB` |
| `ENDB-LISTB` (both external) | 0 | `+ENDB -LISTB` |
| `ENDA-LISTA-(ENDB-LISTB)` in PROGB (ENDA, LISTA external) | -6 | `+ENDA -LISTA` |

Watch the signs inside parentheses.

## Object program generator

| Method | What it must do |
|---|---|
| `Generate(result)` | One `ObjectProgram` per section. |
| `GenerateSection` | Order: H, D, R, T…, M…, E. |
| `CreateHeader` | Name, start, length. |
| `CreateDefineRecord` | `EXTDEF` names with their addresses, or null. |
| `CreateReferRecord` | `EXTREF` names, or null. |
| `CreateTextRecords` | Lines with object code, sorted by address. New record on a gap or above 30 bytes. |
| `CreateModificationRecords` | `section.Modifications` sorted by address. |
| `CreateEndRecord` | First section: the entry address. Others: plain `E`. |

### Formats
| Record | Example |
|---|---|
| H | `H^SUM   ^000000^002F03` |
| D | `D^LISTA ^000007^ENDA  ^00000B` |
| R | `R^LISTB ^ENDB  ` |
| T | `T^000000^07^032004^03100004` (address, length in bytes, codes) |
| M | `M^000004^05^+LISTB` (address, length in half bytes, sign and name) |
| E | `E^000000` or `E` |

A D or R record holds only as many names as fit your course's line width; start another one if there are many.

## You rely on
| Member | What |
|---|---|
| Evronia | Symbols, block numbers, external lists |
| Seif | `ObjectCode` and `section.Modifications` |

## Who relies on you
| Member | Uses |
|---|---|
| Evronia | Evaluator for `EQU` |
| Seif | Evaluator for operands and `WORD` |
| Aya | `ToRecordString()` for `output.obj` |

## How to test alone
Build a `ControlSection` by hand, add symbols (or use a fake `ISymbolTable`), then call `Evaluate`. For records, fill `Lines` with `ObjectCode` values copied from `EXPECTED_OUTPUT.md`.

## Done when
- [ ] The four expressions above give the right value and terms.
- [ ] `csect.asm` records match exactly.
- [ ] No reserved memory appears in a T record.
