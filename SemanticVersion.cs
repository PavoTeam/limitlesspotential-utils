/**
*   MIT License
*
*   Copyright (c) 2026 Mikk155
*
*   Permission is hereby granted, free of charge, to any person obtaining a copy
*   of this software and associated documentation files (the "Software"), to deal
*   in the Software without restriction, including without limitation the rights
*   to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
*   copies of the Software, and to permit persons to whom the Software is
*   furnished to do so, subject to the following conditions:
*
*   The above copyright notice and this permission notice shall be included in all
*   copies or substantial portions of the Software.
*
*   THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
*   IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
*   FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
*   AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
*   LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
*   OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
*   SOFTWARE.
**/

using System.Globalization;

namespace Utils;

/// <summary>
/// Represents a semantic version's major, minor, and patch components.
/// </summary>
public sealed class SemanticVersion : IComparable<SemanticVersion>, IEquatable<SemanticVersion>
{
	public uint Major { get; private set; }
	public uint Minor { get; private set; }
	public uint Patch { get; private set; }

	public SemanticVersion( uint major = 0, uint minor = 0, uint patch = 0 )
	{
		Major = major;
		Minor = minor;
		Patch = patch;
	}

	public SemanticVersion( int major, int minor, int patch ) : this(
			ValidateComponent( major, nameof( major ) ),
			ValidateComponent( minor, nameof( minor ) ),
			ValidateComponent( patch, nameof( patch ) )
		)
	{
	}

	public SemanticVersion( string value, bool fill = false, string separator = "." )
	{
		if( !TryParse( value, out SemanticVersion? parsed, fill, separator ) )
		{
			throw new FormatException( "Invalid semantic version string." );
		}

		Major = parsed!.Major;
		Minor = parsed.Minor;
		Patch = parsed.Patch;
	}

	public void SetMajor( uint major ) => Major = major;
	public void SetMinor( uint minor ) => Minor = minor;
	public void SetPatch( uint patch ) => Patch = patch;

	public void SetMajor( int major ) => Major = ValidateComponent( major, nameof( major ) );
	public void SetMinor( int minor ) => Minor = ValidateComponent( minor, nameof( minor ) );
	public void SetPatch( int patch ) => Patch = ValidateComponent( patch, nameof( patch ) );

	public int CompareTo( SemanticVersion? other )
	{
		if( other is null )
		{
			return 1;
		}

		int comparison = Major.CompareTo( other.Major );

		if( comparison != 0 )
		{
			return comparison;
		}

		comparison = Minor.CompareTo( other.Minor );

		return comparison != 0 ? comparison : Patch.CompareTo( other.Patch );
	}

	public override string ToString() => ToString( "." );

	public string ToString( string separator )
	{
		ArgumentNullException.ThrowIfNull( separator );

		return string.Concat(
			Major.ToString( CultureInfo.InvariantCulture ),
			separator,
			Minor.ToString( CultureInfo.InvariantCulture ),
			separator,
			Patch.ToString( CultureInfo.InvariantCulture )
		);
	}

	public static bool TryParse( string? value, out SemanticVersion? version, bool fill = false, string? separator = "." )
	{
		version = null;

		if( string.IsNullOrEmpty( value ) || string.IsNullOrEmpty( separator ) )
		{
			return false;
		}

		string[] components = value.Split( separator, StringSplitOptions.None );

		if( components.Length > 3 || ( !fill && components.Length != 3 ) )
		{
			return false;
		}

		uint[] parsed = new uint[3];

		for ( int index = 0; index < components.Length; index++ )
		{
			string component = components[index];

			if( component.Length == 0
			|| ( component.Length > 1 && component[0] == '0' )
			|| !uint.TryParse( component, NumberStyles.None, CultureInfo.InvariantCulture, out parsed[index] ) )
			{
				return false;
			}
		}

		version = new SemanticVersion( parsed[0], parsed[1], parsed[2] );

		return true;
	}

	public static SemanticVersion Parse( string value, bool fill = false, string separator = "." )
	{
		ArgumentNullException.ThrowIfNull( value );

		if( !TryParse( value, out SemanticVersion? version, fill, separator ) )
		{
			throw new FormatException( "Invalid semantic version string." );
		}

		return version!;
	}

	public bool Equals( SemanticVersion? other ) => other is not null && Major == other.Major && Minor == other.Minor && Patch == other.Patch;
	public override bool Equals( object? obj ) => obj is SemanticVersion other && Equals( other );

	public override int GetHashCode() => HashCode.Combine( Major, Minor, Patch );

	public static bool operator ==( SemanticVersion? left, SemanticVersion? right ) =>
		ReferenceEquals( left, right ) || left is not null && left.Equals( right );

	public static bool operator !=( SemanticVersion? left, SemanticVersion? right ) => !( left == right );
	public static bool operator <( SemanticVersion? left, SemanticVersion? right ) => Compare( left, right ) < 0;
	public static bool operator <=( SemanticVersion? left, SemanticVersion? right ) => Compare( left, right ) <= 0;
	public static bool operator >( SemanticVersion? left, SemanticVersion? right ) => Compare( left, right ) > 0;
	public static bool operator >=( SemanticVersion? left, SemanticVersion? right ) => Compare( left, right ) >= 0;

	private static int Compare( SemanticVersion? left, SemanticVersion? right )
	{
		if( ReferenceEquals( left, right ) )
		{
			return 0;
		}

		if( left is null )
		{
			return -1;
		}

		return right is null ? 1 : left.CompareTo( right );
	}

	private static uint ValidateComponent( int value, string name )
	{
		if( value < 0 )
		{
			throw new ArgumentOutOfRangeException( name, "Semantic version components cannot be negative." );
		}

		return (uint)value;
	}
}
