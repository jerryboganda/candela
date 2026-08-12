// Mini IL disassembler: dumps methods of matching types with resolved tokens.
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using System.Reflection.PortableExecutable;

string path = args[0];
string typeFilter = args[1];

using var fs = File.OpenRead(path);
using var pe = new PEReader(fs);
MetadataReader md = pe.GetMetadataReader();

string ResolveToken(int token)
{
    var h = MetadataTokens.Handle(token);
    try
    {
        switch (h.Kind)
        {
            case HandleKind.MemberReference:
                var mr = md.GetMemberReference((MemberReferenceHandle)h);
                string parent = "";
                if (mr.Parent.Kind == HandleKind.TypeReference)
                { var tr = md.GetTypeReference((TypeReferenceHandle)mr.Parent); parent = md.GetString(tr.Namespace) + "." + md.GetString(tr.Name); }
                else if (mr.Parent.Kind == HandleKind.TypeDefinition)
                { var td = md.GetTypeDefinition((TypeDefinitionHandle)mr.Parent); parent = md.GetString(td.Namespace) + "." + md.GetString(td.Name); }
                else if (mr.Parent.Kind == HandleKind.TypeSpecification) { parent = "(generic)"; }
                return parent + "::" + md.GetString(mr.Name);
            case HandleKind.TypeReference:
                var tr2 = md.GetTypeReference((TypeReferenceHandle)h);
                return md.GetString(tr2.Namespace) + "." + md.GetString(tr2.Name);
            case HandleKind.TypeDefinition:
                var td2 = md.GetTypeDefinition((TypeDefinitionHandle)h);
                return md.GetString(td2.Namespace) + "." + md.GetString(td2.Name);
            case HandleKind.FieldDefinition:
                var fd = md.GetFieldDefinition((FieldDefinitionHandle)h);
                var dt = md.GetTypeDefinition(fd.GetDeclaringType());
                return md.GetString(dt.Name) + "::" + md.GetString(fd.Name) + " [fielddef]";
            case HandleKind.MethodDefinition:
                var mdd = md.GetMethodDefinition((MethodDefinitionHandle)h);
                var dtd = md.GetTypeDefinition(mdd.GetDeclaringType());
                return md.GetString(dtd.Name) + "::" + md.GetString(mdd.Name) + " [methoddef]";
            default:
                if ((token & unchecked((int)0xFF000000)) == 0x70000000)
                    return "\"" + md.GetUserString(MetadataTokens.UserStringHandle(token)) + "\"";
                return h.Kind.ToString();
        }
    }
    catch { return "tok:" + token.ToString("X8"); }
}

foreach (TypeDefinitionHandle th in md.TypeDefinitions)
{
    TypeDefinition t = md.GetTypeDefinition(th);
    var nsName = md.GetString(t.Namespace);
            var ownName = md.GetString(t.Name);
            string tname = (nsName.Length > 0 ? nsName + "." : "") + ownName;
            var dtH = t.GetDeclaringType();
            if (!dtH.IsNil) { var dtd = md.GetTypeDefinition(dtH); string pfx = md.GetString(dtd.Name); var gH = dtd.GetDeclaringType(); if (!gH.IsNil) { pfx = md.GetString(md.GetTypeDefinition(gH).Name) + "+" + pfx; } tname = (nsName.Length > 0 ? nsName + "." : "") + pfx + "+" + ownName; }
    if (!tname.Contains(typeFilter, StringComparison.OrdinalIgnoreCase)) continue;
    Console.WriteLine("TYPE " + tname);
    foreach (FieldDefinitionHandle fh in t.GetFields())
    {
        FieldDefinition f = md.GetFieldDefinition(fh);
        Console.WriteLine("  FIELD " + md.GetString(f.Name));
    }
    foreach (MethodDefinitionHandle mh in t.GetMethods())
    {
        MethodDefinition m = md.GetMethodDefinition(mh);
        string mname = md.GetString(m.Name);
        if (!mname.Contains("_Lambda")) continue;
        Console.WriteLine("  METHOD " + mname);
        if (m.RelativeVirtualAddress == 0) continue;
        var body = pe.GetMethodBody(m.RelativeVirtualAddress);
        var il = body.GetILBytes();
        int i = 0;
        while (i < il.Length)
        {
            int start = i;
            int op = il[i++];
            if (op == 0xFE) { op = 0xFE00 | il[i++]; }
            string name; int operandSize = 0; string extra = "";
            switch (op)
            {
                case 0x00: name = "nop"; break;
                case 0x02: name = "ldarg.0"; break;
                case 0x03: name = "ldarg.1"; break;
                case 0x04: name = "ldarg.2"; break;
                case 0x05: name = "ldarg.3"; break;
                case 0x06: name = "ldloc.0"; break;
                case 0x07: name = "ldloc.1"; break;
                case 0x08: name = "ldloc.2"; break;
                case 0x09: name = "ldloc.3"; break;
                case 0x0A: name = "stloc.0"; break;
                case 0x0B: name = "stloc.1"; break;
                case 0x0C: name = "stloc.2"; break;
                case 0x0D: name = "stloc.3"; break;
                case 0x0E: name = "ldarg.s"; operandSize = 1; break;
                case 0x11: name = "ldloc.s"; operandSize = 1; break;
                case 0x12: name = "ldloca.s"; operandSize = 1; break;
                case 0x13: name = "stloc.s"; operandSize = 1; break;
                case 0x14: name = "ldnull"; break;
                case 0x15: name = "ldc.i4.m1"; break;
                case 0x16: name = "ldc.i4.0"; break;
                case 0x17: name = "ldc.i4.1"; break;
                case 0x18: name = "ldc.i4.2"; break;
                case 0x19: name = "ldc.i4.3"; break;
                case 0x1A: name = "ldc.i4.4"; break;
                case 0x1B: name = "ldc.i4.5"; break;
                case 0x1C: name = "ldc.i4.6"; break;
                case 0x1D: name = "ldc.i4.7"; break;
                case 0x1E: name = "ldc.i4.8"; break;
                case 0x1F: name = "ldc.i4.s"; operandSize = 1; break;
                case 0x20: name = "ldc.i4"; operandSize = 4; break;
                case 0x21: name = "ldc.i8"; operandSize = 8; break;
                case 0x22: name = "ldc.r4"; operandSize = 4; break;
                case 0x23: name = "ldc.r8"; operandSize = 8; break;
                case 0x25: name = "dup"; break;
                case 0x26: name = "pop"; break;
                case 0x28: name = "call"; operandSize = 4; break;
                case 0x2A: name = "ret"; break;
                case 0x2B: name = "br.s"; operandSize = 1; break;
                case 0x2C: name = "brfalse.s"; operandSize = 1; break;
                case 0x2D: name = "brtrue.s"; operandSize = 1; break;
                case 0x2E: name = "beq.s"; operandSize = 1; break;
                case 0x30: name = "bne.un.s"; operandSize = 1; break;
                case 0x38: name = "br"; operandSize = 4; break;
                case 0x39: name = "brfalse"; operandSize = 4; break;
                case 0x3A: name = "brtrue"; operandSize = 4; break;
                case 0x3B: name = "beq"; operandSize = 4; break;
                case 0x3F: name = "bne.un"; operandSize = 4; break;
                case 0x58: name = "add"; break;
                case 0x59: name = "sub"; break;
                case 0x5F: name = "and"; break;
                case 0x61: name = "or"; break;
                case 0x6C: name = "conv.r8"; break;
                case 0x6F: name = "callvirt"; operandSize = 4; break;
                case 0x72: name = "ldstr"; operandSize = 4; break;
                case 0x73: name = "newobj"; operandSize = 4; break;
                case 0x74: name = "castclass"; operandSize = 4; break;
                case 0x75: name = "isinst"; operandSize = 4; break;
                case 0x7B: name = "ldfld"; operandSize = 4; break;
                case 0x7D: name = "stfld"; operandSize = 4; break;
                case 0x7E: name = "ldsfld"; operandSize = 4; break;
                case 0x80: name = "stsfld"; operandSize = 4; break;
                case 0x8C: name = "box"; operandSize = 4; break;
                case 0x8F: name = "unbox"; operandSize = 4; break;
                case 0x9C: name = "stelem.i1"; break;
                case 0xA0: name = "stelem.ref"; break;
                case 0xDE: name = "leave.s"; operandSize = 1; break;
                case 0xDC: name = "endfinally"; break;
                case 0xFE01: name = "ceq"; break;
                case 0xFE03: name = "cgt"; break;
                case 0xFE04: name = "clt"; break;
                case 0xFE06: name = "ldftn"; operandSize = 4; break;
                case 0xFE07: name = "ldvirtftn"; operandSize = 4; break;
                default: name = "op_" + op.ToString("X2"); break;
            }
            int operand = 0;
            for (int k = 0; k < operandSize; k++) { operand |= il[i + k] << (8 * k); }
            i += operandSize;
            if (operandSize == 4 && (name == "call" || name == "callvirt" || name == "newobj" || name == "ldfld" || name == "stfld" || name == "ldsfld" || name == "stsfld" || name == "ldstr" || name == "castclass" || name == "isinst" || name == "box" || name == "ldftn" || name == "ldvirtftn" || name == "unbox"))
                extra = " ; " + ResolveToken(operand);
            else if (operandSize > 0)
                extra = " ; " + operand;
            Console.WriteLine($"    IL_{start:x4}: {name}{extra}");
        }
    }
}
