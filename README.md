# SIC / SIC/XE Two-Pass Assembler

C# / .NET 8 console application. Team of 5.

**Current state: skeleton only.** The project builds and runs, but the module methods throw `NotImplementedException` with the owner's name. As each member finishes, the program gets further down the pipeline.

Only these parts already work: console input in `Program.cs`, the call order in `Assembler.Assemble`, the two JSON instruction sets, `DiagnosticBag`, the data models, and `OpcodeTable.TryGet` / `GetAll`.

## Run

```bash
dotnet build
dotnet run                        # asks for the instruction set and the file
dotnet run -- 2 Input/sum.asm     # 1 = SIC, 2 = SIC/XE
```

Run from the project folder. Output goes to `Output/`.

## What it does

| Input | Output |
|---|---|
| `.asm` source file + choice of SIC or SIC/XE | `output.lst` (listing), `output.obj` (H, D, R, T, M, E records), `symbols.txt` |

If there are errors, the listing and symbol table are written but `output.obj` is not.

## Folder structure

```
SicXeAssembler/
├── Program.cs                    console input / output                 Aya
├── Data/InstructionSets/         SIC.json, SICXE.json                   Engy
├── Models/                       data passed between modules            shared
├── Interfaces/                   contracts between members              shared
├── Tables/
│   ├── OpcodeTable.cs                                                   Engy
│   ├── DirectiveTable.cs                                                Engy
│   ├── RegisterTable.cs                                                 Engy
│   ├── LiteralTable.cs                                                  Engy
│   ├── SymbolTable.cs                                                   Evronia
│   └── ProgramBlockTable.cs                                             Evronia
├── Core/
│   ├── SourceParser.cs                                                  Engy
│   ├── OperandParser.cs                                                 Engy
│   ├── ConstantParser.cs                                                Engy
│   ├── PassOne.cs                                                       Evronia
│   ├── PassTwo.cs                                                       Seif
│   ├── SicEncoder.cs                                                    Seif
│   ├── SicXeEncoder.cs                                                  Seif
│   ├── ExpressionEvaluator.cs                                           Bebo
│   └── Assembler.cs                                                     Aya
├── Services/
│   ├── ObjectProgramGenerator.cs                                        Bebo
│   ├── FileManager.cs                                                   Aya
│   └── ListingGenerator.cs                                              Aya
├── Input/                        sample programs
├── Output/                       generated files
└── docs/                         member guides and expected output
```

## How it works

```mermaid
flowchart TD
    C[User chooses SIC or SIC/XE] --> L[OpcodeTable.Load JSON]
    L --> P[SourceParser: text to SourceLine]
    F[.asm file] --> P
    P --> P1[PassOne: addresses, symbols, literals, blocks, sections]
    P1 -->|PassOneResult| P2[PassTwo: object code and modifications]
    P2 -->|AssemblyResult| G[ObjectProgramGenerator: H D R T M E]
    G --> O[ListingGenerator and FileManager: output files]
    E[ExpressionEvaluator] -.-> P1
    E -.-> P2
    S[SicEncoder or SicXeEncoder] -.-> P2
```

1. **Data first.** The chosen JSON file is loaded. The parser needs the mnemonics to tell a label from an instruction.
2. **Parsing.** Each text line becomes a `SourceLine` (label, operation, operand, comment).
3. **Pass 1.** Computes LOC for every line and fills the tables of each control section. After the whole file, it gives program blocks their start addresses and turns block offsets into final addresses.
4. **Pass 2.** Uses those tables to build the object code of each line and collects what the loader must modify.
5. **Records.** One object program per control section.
6. **Output.** Listing, symbol table and object file.

## Supported features

| Feature | SIC | SIC/XE |
|---|---|---|
| Directives `START END BYTE WORD RESB RESW` | yes | yes |
| `EQU`, expressions | yes | yes |
| Literals, `LTORG` | yes | yes |
| Program blocks `USE` | yes | yes |
| Indexed `,X` | yes | yes |
| Formats 1, 2, 4 | no | yes |
| `#` and `@` | no | yes |
| `BASE`, `NOBASE` | no | yes |
| `CSECT`, `EXTDEF`, `EXTREF` | no | yes |
| M records | no | yes |

Using a "no" feature must produce a clear error. `ORG` is not included.

## Input format

- One statement per line: `[label] operation [operand] [. comment]`, separated by spaces or tabs.
- A line starting with `.` is a comment.
- Mnemonics and directives are not case sensitive.
- `C'..'` and `X'..'` may use straight quotes `'` or the curly quotes `’` that Word produces.
- Spaces after commas are allowed: `TABLE, X`.
- `START` takes a **hexadecimal** address. `RESB`, `RESW`, `WORD` and `#n` take **decimal** numbers.

## Rules everyone must follow

These are decisions the modules rely on. Change one only if the whole team agrees.

1. `SourceLine.Operation` never includes `+`. Use `IsExtended`.
2. During Pass 1, symbol and literal addresses are **offsets inside their block**. After Pass 1 they are **final addresses**. Absolute symbols are never moved.
3. `ControlSection.Lines` holds every source line in source order, including comments, plus one line per placed literal.
4. User mistakes go to `DiagnosticBag`. Do not crash. The evaluator throws `ExpressionException` and its caller turns it into a diagnostic.
5. M record addresses are relative to the start of the control section.
6. Every M record has a sign and a name: `M^000007^05^+SUM`. Some courses write only `M^000007^05` for programs without external symbols. If yours does, change `ModificationRecord.ToRecordString`.
7. Record fields are separated by `^`, hex is upper case, names are padded to 6 characters.
8. A new T record starts when the next object code does not begin where the previous one ended, or when the record would pass 30 bytes.
9. Do not rename public members or change interfaces alone.

## Team documents

| Member | Guide | Branch |
|---|---|---|
| Engy | [Parsing and data](docs/Engy.md) | `feature/parser` |
| Evronia | [Pass 1](docs/Evronia.md) | `feature/pass-one` |
| Seif | [Pass 2 and encoding](docs/Seif.md) | `feature/pass-two` |
| Bebo | [Expressions and records](docs/Bebo.md) | `feature/expressions-records` |
| Aya | [Integration, listing, testing](docs/Aya.md) | `feature/integration` |

[Expected output for the sample programs](docs/EXPECTED_OUTPUT.md)

## Who relies on whom

```mermaid
flowchart LR
    Engy[Engy: Parsing and data] --> Evronia[Evronia: Pass 1]
    Engy --> Seif[Seif: Pass 2]
    Evronia --> Seif
    Bebo[Bebo: Expressions and records] --> Evronia
    Bebo --> Seif
    Seif --> Bebo
    Engy --> Aya[Aya: Integration]
    Evronia --> Aya
    Seif --> Aya
    Bebo --> Aya
```

An arrow means "is needed by". Nobody has to wait: every dependency is behind an interface or a plain model, so you can build the input objects by hand or write a small fake class.

## 3-day plan

| Day | Goal | Order of merging |
|---|---|---|
| 1 | Each module written and tried alone. Engy's work and Aya's file reading merged by evening. | Engy, then Aya |
| 2 | `sum.asm` and `strcpy.asm` give the expected output. | Evronia, Bebo evaluator, Seif, Bebo records, Aya listing |
| 3 | Literals, blocks, control sections, error cases, university exercises, demo. | fixes |

## Rules for using AI tools

- Ask it to read the existing project before writing code.
- Ask for your module only, with no duplicate classes and no interface changes.
- Ask for test cases.
- Check the hex results against `EXPECTED_OUTPUT.md` and your university examples.
#   S I C - X E - T w o - P a s s - A s s e m b l e r 
 
 