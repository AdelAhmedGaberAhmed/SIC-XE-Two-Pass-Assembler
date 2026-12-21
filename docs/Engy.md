# Engy: Parsing and Data

Branch: `feature/parser`

You turn files into objects. Everyone else works on what you produce, so **your work should be merged first**.

## Your files

| File | Purpose |
|---|---|
| `Data/InstructionSets/SIC.json`, `SICXE.json` | Already filled (26 and 59 instructions). Check them against your textbook table. |
| `Tables/OpcodeTable.cs` | Load and look up instructions |
| `Tables/DirectiveTable.cs` | Is this word a directive? |
| `Tables/RegisterTable.cs` | Register name to number |
| `Tables/LiteralTable.cs` | Literals of one control section |
| `Core/SourceParser.cs` | Text to `SourceLine` |
| `Core/OperandParser.cs` | Operand to mode, index, expression |
| `Core/ConstantParser.cs` | `C'..'` and `X'..'` to bytes |

Your models: `InstructionDefinition`, `SourceLine`, `Operand`, `Literal`.

## Methods

### OpcodeTable
| Method | What it must do |
|---|---|
| `void Load(string filePath)` | Clear, read the JSON, fill the dictionary. A missing or bad file is an exception with a clear message. |
| `bool TryGet(string, out InstructionDefinition?)` | Done. Case insensitive. |
| `IReadOnlyCollection<InstructionDefinition> GetAll()` | Done. |
| `private ReadJson`, `ToDefinition`, `ParseOpcode` | Use `System.Text.Json`. `ParseOpcode("B4")` is `0xB4`. |

### SourceParser
| Method | What it must do |
|---|---|
| `Parse(textLines, diagnostics)` | One `SourceLine` per input line, line numbers from 1, blank and comment lines included. |
| `ParseLine` | Build one `SourceLine`. |
| `NormalizeQuotes` | Change `‘ ’` (and `\u0091 \u0092`) to `'`. |
| `SplitComment` | A `.` starts a comment, **except inside quotes**. |
| `Tokenize` | Split on spaces and tabs, but keep `C'HELLO WORLD'` and `=C'A B'` whole. |
| `IsOperation` | Mnemonic (with or without `+`) or directive. |
| `JoinOperand` | `TABLE,` + `X` becomes `TABLE,X`. |

**Label rule**, in this order:
1. The line does not start with a space or tab, has a second token, and the second token is an operation: the first token is the label.
2. Otherwise, if the first token is an operation: there is no label.
3. Otherwise, if the line starts with a space or tab: the first token is an unknown operation (report it).
4. Otherwise: the first token is the label, the second is an unknown operation (report it).

`RSUB` has no operand. `END` may have no operand.

### OperandParser
| Input | Mode | Indexed | Literal | Expression |
|---|---|---|---|---|
| `VALUE` | Simple | no | no | `VALUE` |
| `#100` | Immediate | no | no | `100` |
| `@RETADR` | Indirect | no | no | `RETADR` |
| `TABLE,X` | Simple | yes | no | `TABLE` |
| `=C'EOF'` | Simple | no | yes | `=C'EOF'` |

The private helpers `GetMode` and `HasIndex` handle the prefix and the `,X`.

`SplitList("LISTA,ENDA")` gives two names. It is also used for format 2 registers.

### ConstantParser
`IsConstant(text)` says whether the text is `C'..'` or `X'..'`. `ToBytes(text)` converts it, using the private `FromCharacters` and `FromHex`.

- `C'EOF'` → `45 4F 46` (ASCII).
- `X'05'` → `05`. An odd number of digits or a non-hex digit is an error: throw `FormatException`.

### LiteralTable
| Method | What it must do |
|---|---|
| `Add(text, lineNumber)` | Return the existing literal if the same text is already there, otherwise create it. |
| `TryGet` | Look up by text. |
| `GetPending()` | Literals with `Address == null`, in the order added. |
| `Place(literal, address, blockNumber)` | Give it its address. |
| `GetAll()` | All literals. |
| `private GetLiteralBytes(text)` | Drop the `=` and use the constant parser. |

### RegisterTable and DirectiveTable
The data is already in the classes. Write `TryGetNumber` and `IsDirective`.

## You rely on
Nobody. You only need the models.

## Who relies on you
| Member | Uses |
|---|---|
| Evronia | `SourceLine`, `IOpcodeTable`, `IOperandParser`, `IConstantParser`, `ILiteralTable` |
| Seif | `IOperandParser`, `IConstantParser`, `IRegisterTable`, `ILiteralTable` |
| Aya | Your diagnostics for bad input |

## How to test alone

```csharp
var opcodes = new OpcodeTable();
opcodes.Load("Data/InstructionSets/SICXE.json");
var parser = new SourceParser(opcodes, new DirectiveTable());
var lines = parser.Parse(File.ReadAllLines("Input/sum.asm"), new DiagnosticBag());
// print Label | Operation | IsExtended | Operand for every line
```

## Done when
- [ ] Both JSON files load (26 and 59 entries).
- [ ] All files in `Input/` parse with the correct columns.
- [ ] `SRCE, X` and curly quotes work.
- [ ] `+LDB` gives `Operation = LDB`, `IsExtended = true`.
- [ ] A `.` inside `C'..'` is not treated as a comment.
