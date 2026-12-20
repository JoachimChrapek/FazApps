namespace FazApps.Versioning;

public class SemanticVersion
{
    public int Major { get; }
    public int Minor { get; }
    public int Patch { get; }
    
    public string? Metadata { get; }

    public SemanticVersion(int major, int minor, int patch, string? metadata = null)
    {
        Major = major;
        Minor = minor;
        Patch = patch;
        Metadata = metadata;
    }

    public override string ToString()
    {
        var version = Major + "." + Minor + "." + Patch;

        if (Metadata != null)
        {
            version += "-" + Metadata;
        }

        return version;
    }

    public static bool operator ==(SemanticVersion a, SemanticVersion b)
    {
        if (ReferenceEquals(a, b))
        {
            return true;
        }

        if (ReferenceEquals(a, null) || ReferenceEquals(b, null))
        {
            return false;
        }
        
        return a.Major == b.Major && a.Minor == b.Minor && a.Patch == b.Patch && a.Metadata == b.Metadata;
    }

    public static bool operator !=(SemanticVersion a, SemanticVersion b)
    {
        return !(a == b);
    }

    public static bool operator >(SemanticVersion a, SemanticVersion b)
    {
        if (a.Major > b.Major)
        {
            return true;
        }

        if (a.Major < b.Major)
        {
            return false;
        }
        
        if (a.Minor > b.Minor)
        {
            return true;
        }

        if (a.Minor < b.Minor)
        {
            return false;
        }
        
        return a.Patch > b.Patch;
    }

    public static bool operator <(SemanticVersion a, SemanticVersion b)
    {
        return b > a;
    }
    
    public static bool operator >=(SemanticVersion a, SemanticVersion b)
    {
        return a > b || a == b;
    }

    public static bool operator <=(SemanticVersion a, SemanticVersion b)
    {
        return a < b || a == b;
    }

    public static bool TryParse(string versionString, out SemanticVersion version)
    {
        version = new SemanticVersion(0, 0, 0);
        
        string? metadata = null;
        var metadataPrefixIndex = versionString.IndexOf('-', StringComparison.InvariantCultureIgnoreCase);

        if (metadataPrefixIndex != -1)
        {
            metadata = versionString.Substring(metadataPrefixIndex + 1);
            versionString = versionString.Substring(0, metadataPrefixIndex);
        }
        
        var versionPartsStrings = versionString.Split('.');

        if (versionPartsStrings.Length != 3)
        {
            return false;
        }

        var versionParts = new int[3];

        for (var i = 0; i < versionPartsStrings.Length; i++)
        {
            if (!int.TryParse(versionPartsStrings[i], out var result))
            {
                return false;
            }

            versionParts[i] = result;
        }
        
        version = new SemanticVersion(versionParts[0], versionParts[1], versionParts[2], metadata);
        return true;
    }
}