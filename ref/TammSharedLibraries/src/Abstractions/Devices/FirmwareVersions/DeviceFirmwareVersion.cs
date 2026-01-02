using System.Globalization;
using System.Linq;

namespace Terranova.Tamm.Abstractions.Devices;

/// <summary>
/// Provides functionality for managing and comparing firmware versions.
/// </summary>
public class DeviceFirmwareVersion
{
    /// <summary>
    /// The character used to separate different firmware versions in a sequence.
    /// </summary>
    public const char Separator = '/';

    /// <summary>
    /// Stores the parsed version numbers of the firmware.
    /// </summary>
    protected uint[] _innerVersions;

    /// <summary>
    /// The zero-based index of the firmware version to be used for comparison.
    /// </summary>
    protected int _index;

    /// <summary>
    /// Indicates whether the first version field represents the model.
    /// </summary>
    protected bool _isFirstAModel;

    /// <summary>
    /// Initializes a new instance of the <see cref="DeviceFirmwareVersion"/> class.
    /// This constructor is protected and intended for derived classes.
    /// </summary>
    protected DeviceFirmwareVersion()
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="DeviceFirmwareVersion"/> class
    /// with the specified firmware version string.
    /// </summary>
    /// <param name="version">The firmware version string in standard format.</param>
    public DeviceFirmwareVersion(string version)
        : this(0, version) 
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="DeviceFirmwareVersion"/> class
    /// with the specified index and firmware version sequence.
    /// </summary>
    /// <param name="index">The zero-based index of the firmware version to use for comparison.</param>
    /// <param name="versions">The sequence of firmware versions in standard format, separated by <see cref="Separator"/>.</param>
    public DeviceFirmwareVersion(int index, string versions)
    {
        _isFirstAModel = false;
        _index = index;

        Initialize(versions);
    }

    /// <summary>
    /// Initializes the firmware version by parsing the provided version string.
    /// </summary>
    /// <param name="versions">The sequence of firmware versions in standard format.</param>
    private void Initialize(string versions)
    {
        if (!Renew(versions))
        {
            _innerVersions = null;
        }
    }

    /// <summary>
    /// Updates the firmware version by parsing the provided version string.
    /// </summary>
    /// <param name="versions">The sequence of firmware versions in standard format.</param>
    /// <returns><c>true</c> if the version was successfully updated; otherwise, <c>false</c>.</returns>
    public virtual bool Renew(string versions)
    {
        if (string.IsNullOrWhiteSpace(versions))
            return false;

        // STANDARD FORMAT
        // Version is stored as a sequence of decimal digits separated by dots.
        // Firmware versions for different parts are separated by '/'.
        // The 'index' specifies which of these should be used for comparison.
        // Example: "1.09/2.24"
        string[] parts = versions.Split(Separator);

        if (parts.Length <= _index)
            return false;

        _innerVersions = ExtractVersion(parts[_index]);

        return _innerVersions != null && _innerVersions.Length > 0;
    }

    /// <summary>
    /// Extracts a version as an array of unsigned integers from a string in decimal format.
    /// </summary>
    /// <param name="version">The version string in decimal format.</param>
    /// <returns>An array of unsigned integers representing the version.</returns>
    public static uint[] ExtractVersion(string version)
    {
        return GetVersion(version, NumberStyles.None);
    }

    /// <summary>
    /// Extracts a version as an array of unsigned integers from a string in hexadecimal format.
    /// </summary>
    /// <param name="version">The version string in hexadecimal format.</param>
    /// <returns>An array of unsigned integers representing the version.</returns>
    public static uint[] ExtractHexVersion(string version)
    {
        return GetVersion(version, NumberStyles.HexNumber);
    }

    /// <summary>
    /// Parses a version string into an array of unsigned integers.
    /// </summary>
    /// <param name="version">The version string to parse.</param>
    /// <param name="sty">The number style to use for parsing.</param>
    /// <returns>An array of unsigned integers representing the version, or an empty array if parsing fails.</returns>
    private static uint[] GetVersion(string version, NumberStyles sty)
    {
        if (string.IsNullOrWhiteSpace(version))
            return new uint[0];

        string[] parts = version.Split('.');
        uint[] result = new uint[parts.Length];

        for (int i = 0; i < parts.Length; i++)
        {
            if (!uint.TryParse(parts[i], sty, null, out result[i]))
                return new uint[0];
        }

        return result;
    }

    /// <summary>
    /// Determines whether the current firmware version is greater than or equal to the specified version.
    /// </summary>
    /// <param name="targetVersion">The target version as an array of unsigned integers.</param>
    /// <returns><c>true</c> if the current version is greater than or equal to the target version; otherwise, <c>false</c>.</returns>
    public bool IsAtLeast(params uint[] targetVersion)
    {
        if (_innerVersions is null || targetVersion?.Length == 0)
            return false;

        if (_isFirstAModel && _innerVersions[0] != targetVersion[0])
            return false;

        for (int i = 0; i < _innerVersions.Length && i < targetVersion.Length; i++)
        {
            if (_innerVersions[i] > targetVersion[i])
                return true;

            if (_innerVersions[i] < targetVersion[i])
                return false;
        }

        return _innerVersions.Length >= targetVersion.Length;
    }

    /// <summary>
    /// Determines whether the current firmware version is less than or equal to the specified version.
    /// </summary>
    /// <param name="targetVersion">The target version as an array of unsigned integers.</param>
    /// <returns><c>true</c> if the current version is less than or equal to the target version; otherwise, <c>false</c>.</returns>
    public bool IsAtMax(params uint[] targetVersion)
    {
        if (_innerVersions is null || targetVersion?.Length == 0)
            return false;

        if (_isFirstAModel && _innerVersions[0] != targetVersion[0])
            return false;

        for (int i = 0; i < _innerVersions.Length && i < targetVersion.Length; i++)
        {
            if (_innerVersions[i] > targetVersion[i])
                return false;

            if (_innerVersions[i] < targetVersion[i])
                return true;
        }

        return _innerVersions.Length <= targetVersion.Length;
    }

    /// <summary>
    /// Determines whether the current firmware version matches the specified version fields exactly.
    /// The current version must contain at least the number of fields provided in the target version.
    /// </summary>
    /// <param name="targetVersion">The target version as an array of unsigned integers.</param>
    /// <returns><c>true</c> if the current version matches the target version fields; otherwise, <c>false</c>.</returns>
    /// <example>
    /// Examples:
    /// <list type="bullet">
    /// <item>
    /// <description>2.1 conforms to 2.1.x</description>
    /// </item>
    /// <item>
    /// <description>3 conforms to 3.x</description>
    /// </item>
    /// <item>
    /// <description>2.1 does NOT conform to 2</description>
    /// </item>
    /// <item>
    /// <description>2.1 does NOT conform to 2.2.0</description>
    /// </item>
    /// </list>
    /// </example>
    public bool IsConformTo(params uint[] targetVersion)
    {
        if (_innerVersions is null || targetVersion?.Length == 0)
            return false;

        if (_innerVersions.Length < targetVersion.Length)
            return false;

        for (int i = 0; i < targetVersion.Length; i++)
        {
            if (_innerVersions[i] != targetVersion[i])
                return false;
        }

        return true;
    }

    /// <summary>
    /// Gets a value indicating whether the firmware version is unknown or not parsed.
    /// </summary>
    public bool IsUnknown => _innerVersions is null;

    /// <summary>
    /// Returns a string representation of the firmware version.
    /// </summary>
    /// <returns>A string representation of the firmware version, or "UNKNOWN" if the version is not parsed.</returns>
    public override string ToString()
    {
        if (_innerVersions is null)
            return "UNKNOWN";

        return string.Join(".", _innerVersions.Select(t => t.ToString()));
    }
}
