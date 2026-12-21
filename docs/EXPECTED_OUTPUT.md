# Expected output

Use these results to check your modules. The listing tables show the lines that take memory (plus BASE); your real `output.lst` keeps every source line.

## 1. SUM (SIC/XE)

Input: `Input/sum.asm`, choice 2. This program needs SIC/XE (`+`, `#`, `BASE`, `LDB`), so with choice 1 it must report errors.

Program length: `002F03`

**Symbol table**

| Symbol | Address |
|---|---|
| FIRST | 0000 |
| LOOP | 000A |
| COUNT | 001D |
| TABLE | 0020 |
| TABLE2 | 1790 |
| TOTAL | 2F00 |

**Listing**

| LOC | Label | Operation | Operand | Object code |
|---|---|---|---|---|
| 0000 | `FIRST` | `LDX` | `#0` | `050000` |
| 0003 |  | `LDA` | `#0` | `010000` |
| 0006 |  | `+LDB` | `#TABLE2` | `69101790` |
| 000A |  | `BASE` | `TABLE2` |  |
| 000A | `LOOP` | `ADD` | `TABLE,X` | `1BA013` |
| 000D |  | `ADD` | `TABLE2,X` | `1BC000` |
| 0010 |  | `TIX` | `COUNT` | `2F200A` |
| 0013 |  | `JLT` | `LOOP` | `3B2FF4` |
| 0016 |  | `+STA` | `TOTAL` | `0F102F00` |
| 001A |  | `RSUB` |  | `4F0000` |
| 001D | `COUNT` | `RESW` | `1` |  |
| 0020 | `TABLE` | `RESW` | `2000` |  |
| 1790 | `TABLE2` | `RESW` | `2000` |  |
| 2F00 | `TOTAL` | `RESW` | `1` |  |

**output.obj**

```text
H^SUM   ^000000^002F03
T^000000^1D^050000^010000^69101790^1BA013^1BC000^2F200A^3B2FF4^0F102F00^4F0000
M^000007^05^+SUM
M^000017^05^+SUM
E^000000
```

## 2. STRCPY (SIC)

Input: `Input/strcpy.asm`, choice 1. The source has `SRCE` in `LDCH` but `SREC` as the label. `strcpy.asm` uses `SRCE` in both places.

Program length: `000025`

**Symbol table**

| Symbol | Address |
|---|---|
| STRT | 4000 |
| LOOP | 4003 |
| SRCE | 400F |
| DEST | 4017 |
| INIT | 401F |
| LEN | 4022 |

**Listing**

| LOC | Label | Operation | Operand | Object code |
|---|---|---|---|---|
| 4000 | `STRT` | `LDX` | `INIT` | `04401F` |
| 4003 | `LOOP` | `LDCH` | `SRCE,X` | `50C00F` |
| 4006 |  | `STCH` | `DEST,X` | `54C017` |
| 4009 |  | `TIX` | `LEN` | `2C4022` |
| 400C |  | `JLT` | `LOOP` | `384003` |
| 400F | `SRCE` | `BYTE` | `C'ABCDEFGH'` | `4142434445464748` |
| 4017 | `DEST` | `RESB` | `8` |  |
| 401F | `INIT` | `WORD` | `0` | `000000` |
| 4022 | `LEN` | `WORD` | `8` | `000008` |

**output.obj**

```text
H^STRCPY^004000^000025
T^004000^17^04401F^50C00F^54C017^2C4022^384003^4142434445464748
T^00401F^06^000000^000008
E^004000
```

## 3. STRCPY (SIC/XE)

Same file with choice 2. Same addresses, different object code, because SIC/XE uses PC-relative addressing.

Program length: `000025`

**Symbol table**

| Symbol | Address |
|---|---|
| STRT | 4000 |
| LOOP | 4003 |
| SRCE | 400F |
| DEST | 4017 |
| INIT | 401F |
| LEN | 4022 |

**Listing**

| LOC | Label | Operation | Operand | Object code |
|---|---|---|---|---|
| 4000 | `STRT` | `LDX` | `INIT` | `07201C` |
| 4003 | `LOOP` | `LDCH` | `SRCE,X` | `53A009` |
| 4006 |  | `STCH` | `DEST,X` | `57A00E` |
| 4009 |  | `TIX` | `LEN` | `2F2016` |
| 400C |  | `JLT` | `LOOP` | `3B2FF4` |
| 400F | `SRCE` | `BYTE` | `C'ABCDEFGH'` | `4142434445464748` |
| 4017 | `DEST` | `RESB` | `8` |  |
| 401F | `INIT` | `WORD` | `0` | `000000` |
| 4022 | `LEN` | `WORD` | `8` | `000008` |

**output.obj**

```text
H^STRCPY^004000^000025
T^004000^17^07201C^53A009^57A00E^2F2016^3B2FF4^4142434445464748
T^00401F^06^000000^000008
E^004000
```

## 4. Program blocks and literals (SIC/XE)

Input: `Input/blocks.asm`. LOC is the offset inside the block.

Program length: `001016`

| Block | Number | Start | Length |
|---|---|---|---|
| (default) | 0 | 0000 | 0010 |
| CDATA | 1 | 0010 | 0006 |
| CBLKS | 2 | 0016 | 1000 |

**Symbol table**

| Symbol | Address |
|---|---|
| FIRST | 0000 |
| COUNT | 0010 |
| RETADR | 0013 |
| BUFFER | 0016 |

**Literal table**

| Literal | Address |
|---|---|
| `=C'EOF'` | 000C |
| `=X'05'` | 000F |

**Listing**

| LOC | Block | Label | Operation | Operand | Object code |
|---|---|---|---|---|---|
| 0000 | 0 | `FIRST` | `LDA` | `=C'EOF'` | `032009` |
| 0003 | 0 |  | `STA` | `BUFFER` | `0F2010` |
| 0006 | 0 |  | `LDCH` | `=X'05'` | `532006` |
| 0000 | 1 | `COUNT` | `RESW` | `1` |  |
| 0009 | 0 |  | `J` | `@RETADR` | `3E2007` |
| 0003 | 1 | `RETADR` | `RESW` | `1` |  |
| 0000 | 2 | `BUFFER` | `RESB` | `4096` |  |
| 000C | 0 | `*` | `=C'EOF'` |  | `454F46` |
| 000F | 0 | `*` | `=X'05'` |  | `05` |

**output.obj**

```text
H^BLOCKS^000000^001016
T^000000^10^032009^0F2010^532006^3E2007^454F46^05
E^000000
```

## 5. Control sections (SIC/XE)

Input: `Input/csect.asm`. Each section has its own H to E records.

### Section PROGA

Program length: `000011`

**Symbol table**

| Symbol | Address |
|---|---|
| REF1 | 0000 |
| REF2 | 0003 |
| LISTA | 0007 |
| ENDA | 000B |
| REF3 | 000B |
| REF4 | 000E |

**Listing**

| LOC | Label | Operation | Operand | Object code |
|---|---|---|---|---|
| 0000 | `REF1` | `LDA` | `LISTA` | `032004` |
| 0003 | `REF2` | `+LDA` | `LISTB+4` | `03100004` |
| 0007 |  | `RESB` | `4` |  |
| 000B | `REF3` | `WORD` | `ENDA-LISTA+LISTB` | `000004` |
| 000E | `REF4` | `WORD` | `ENDB-LISTB` | `000000` |

### Section PROGB

Program length: `00000D`

**Symbol table**

| Symbol | Address |
|---|---|
| LISTB | 0000 |
| ENDB | 0006 |

**Listing**

| LOC | Label | Operation | Operand | Object code |
|---|---|---|---|---|
| 0000 |  | `RESB` | `6` |  |
| 0006 |  | `+LDT` | `LISTA` | `77100000` |
| 000A |  | `WORD` | `ENDA-LISTA-(ENDB-LISTB)` | `FFFFFA` |

**output.obj**

```text
H^PROGA ^000000^000011
D^LISTA ^000007^ENDA  ^00000B
R^LISTB ^ENDB  
T^000000^07^032004^03100004
T^00000B^06^000004^000000
M^000004^05^+LISTB
M^00000B^06^+LISTB
M^00000E^06^+ENDB
M^00000E^06^-LISTB
E^000000
H^PROGB ^000000^00000D
D^LISTB ^000000^ENDB  ^000006
R^LISTA ^ENDA  
T^000006^07^77100000^FFFFFA
M^000007^05^+LISTA
M^00000A^06^+ENDA
M^00000A^06^-LISTA
E
```

## 6. Error case

`Input/strcpy_with_typo.asm` is the STRCPY program exactly as first written. It must report:

```text
Line 3: Error: Undefined symbol 'SRCE'
```

No `output.obj` is produced.
