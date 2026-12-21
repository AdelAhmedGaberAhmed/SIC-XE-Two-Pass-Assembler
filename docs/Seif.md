# Seif: Pass 2 and Instruction Encoding

Branch: `feature/pass-two`

You turn every line that produces bytes into object code.

## Your files

| File | Purpose |
|---|---|
| `Core/PassTwo.cs` | The second pass |
| `Core/SicEncoder.cs` | Standard SIC |
| `Core/SicXeEncoder.cs` | SIC/XE formats 1 to 4 |

Your models: `InstructionEncodingRequest`, `EncodedInstruction`.

## Methods

### PassTwo
| Method | What it must do |
|---|---|
| `Run(passOne, diagnostics)` | Process every section and return the `AssemblyResult`. |
| `ProcessSection` | Clear BASE, then handle each line by type. |
| `EncodeInstructionLine` | Build the request, call the encoder, store `ObjectCode`, add the modifications to the section. |
| `EncodeByte` | Constant bytes. |
| `EncodeWord` | Evaluate, store 3 bytes (two's complement if negative), make one M record (length 06) per relocation term. |
| `EncodeLiteral` | Copy the literal's bytes. |
| `SetBase` / `ClearBase` | `BASE symbol` sets `_baseAddress`, `NOBASE` removes it. |
| `CheckExternalDefinitions` | Every `EXTDEF` name must be defined in the section. |

In SIC mode, add **no** modification records.

### SicEncoder
| Method | What it must do |
|---|---|
| `Encode` | `opcode (8) · x (1) · address (15)`. `RSUB` is `4C0000`. `#`, `@`, `+`, format 1/2 are errors. |
| `ResolveAddress` | Symbol, literal, number or expression to an address (0 to 32767). |
| `Pack` | Build the 3 bytes. |

Example: `STCH DEST,X` with `DEST = 4017` → `54 C017`.

### SicXeEncoder

| Format | Layout |
|---|---|
| 1 | `opcode` |
| 2 | `opcode · r1 (4) · r2 (4)` |
| 3 | `opcode (6) · n i x b p e · disp (12)` |
| 4 | `opcode (6) · n i x b p e · address (20)` |

First byte of format 3 and 4: `opcode + 2*n + i`.

| Operand | n | i |
|---|---|---|
| `VALUE` | 1 | 1 |
| `#VALUE` | 0 | 1 |
| `@VALUE` | 1 | 0 |

**Format 2 special cases:** `CLEAR r` and `TIXR r` use `r2 = 0`. `SHIFTL r,n` and `SHIFTR r,n` store `n - 1`. `SVC n` stores `n` in the first field.

**Format 3 target:**
1. No operand (`RSUB`): disp 0, b = p = 0.
2. A number (`#3`) or an absolute symbol (`#MAXLEN`): put the value directly, b = p = 0, range 0 to 4095.
3. A relative address: try **PC-relative** (`-2048` to `2047`, two's complement), p = 1.
4. Else **base-relative** (`0` to `4095`) if BASE is set, b = 1.
5. Else error: "displacement out of range, use +".
6. An external symbol in format 3 is an error.

`ProgramCounter` is the address of the next instruction.

**Format 4:** the 20-bit field holds the address. Relative target: one M record, address = instruction address + 1 (relative to section start), length 05, `+section name`. External terms: one M record each. A constant (`+LDT #4096`) needs none.

| Method | What it must do |
|---|---|
| `Encode` | Choose the format from `Line.Format`. |
| `EncodeFormat1..4` | As above. |
| `ResolveTarget` | Literal: address from the literal table (relative). Otherwise call the evaluator. |
| `TryPcRelative`, `TryBaseRelative` | Range checks. |
| `GetIndirectImmediateFlags` | The n and i table. |
| `PackFormat3`, `PackFormat4` | Bit packing. |

### Worked examples (from `sum.asm`)
| Source | Object | Why |
|---|---|---|
| `LDX #0` | `050000` | immediate constant |
| `+LDB #TABLE2` | `69101790` | format 4, M record at `000007` |
| `ADD TABLE,X` | `1BA013` | x and p, `0020 - 000D = 13` |
| `ADD TABLE2,X` | `1BC000` | PC too far, base-relative |
| `JLT LOOP` | `3B2FF4` | negative displacement |

## You rely on
| Member | What |
|---|---|
| Engy | Operand parser, constant parser, register table |
| Evronia | `PassOneResult` |
| Bebo | Expression evaluator |

## Who relies on you
| Member | Uses |
|---|---|
| Bebo | `ObjectCode` of each line and `section.Modifications` |
| Aya | `AssemblyResult` for the listing |

## How to test alone
The encoders only need a request. Build a `ControlSection` by hand and write a fake evaluator:

```csharp
class FakeEvaluator : IExpressionEvaluator
{
    public ExpressionResult Evaluate(string expression, ExpressionContext context) =>
        new() { Value = 0x1790, Type = ExpressionType.Relative,
                Terms = [new RelocationTerm("SUM", '+')] };
}
```

## Done when
- [ ] All four formats and three addressing modes work.
- [ ] `sum.asm` and `strcpy.asm` object codes match, in both modes where valid.
- [ ] Out-of-range and undefined symbol are diagnostics, not crashes.
