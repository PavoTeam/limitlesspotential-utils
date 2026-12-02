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

using System.Runtime.Versioning;
using System.Security;
using System.Text.RegularExpressions;
using Microsoft.Win32;

namespace Utils.Steam;

/// <summary>
/// Provides cross-platform utilities to locate Steam and game installations.
/// </summary>
public static partial class Path
{
	[SupportedOSPlatform( "windows" )]
	public static string? SteamWindows()
	{
		try
		{
			string? path = Registry.GetValue( @"HKEY_LOCAL_MACHINE\SOFTWARE\WOW6432Node\Valve\Steam", "InstallPath", null ) as string
				?? Registry.GetValue( @"HKEY_LOCAL_MACHINE\SOFTWARE\Valve\Steam", "InstallPath", null ) as string;

			return Directory.Exists( path ) ? path : null;
		}
		catch( Exception error ) when( error is SecurityException or IOException or UnauthorizedAccessException )
		{
			return null;
		}
	}

	public static string? SteamLinux()
	{
		string home = Environment.GetFolderPath( Environment.SpecialFolder.UserProfile );

		string[] candidates = {
			System.IO.Path.Join( home, ".local", "share", "Steam" ),
			System.IO.Path.Join( home, ".steam", "steam" ),
			System.IO.Path.Join( home, ".steam", "debian-installation" ),
			System.IO.Path.Join( home, ".var", "app", "com.valvesoftware.Steam", ".local", "share", "Steam" )
		};

		return candidates.FirstOrDefault( Directory.Exists );
	}

	/// <summary>
	/// Gets the full path to the Steam installation.
	/// </summary>
	public static string? Steam()
	{
		if( OperatingSystem.IsWindows() )
			return SteamWindows();

		if( OperatingSystem.IsLinux() )
			return SteamLinux();

		return null;
	}

	[GeneratedRegex( @"""path""\s+""([^""]+)""", RegexOptions.Compiled )]
	private static partial Regex LibraryPathRegex();

	/// <summary>
	/// Gets the full path to the game installation with the given folder name.
	/// </summary>
	public static string? Game( string gameFolderName )
	{
		string? steamPath = Steam();

		if( string.IsNullOrWhiteSpace( steamPath ) )
			return null;

		string defaultGamePath = System.IO.Path.Join( steamPath, "steamapps", "common", gameFolderName );

		if( Directory.Exists( defaultGamePath ) )
			return defaultGamePath;

		string vdfPath = System.IO.Path.Join( steamPath, "steamapps", "libraryfolders.vdf" );

		if( !File.Exists( vdfPath ) )
			return null;

		string vdfContent = File.ReadAllText( vdfPath );

		foreach( Match match in LibraryPathRegex().Matches( vdfContent ) )
		{
			string libraryPath = match.Groups[1].Value.Replace( @"\\", @"\" );
			string gamePath = System.IO.Path.Join( libraryPath, "steamapps", "common", gameFolderName );

			if( Directory.Exists( gamePath ) )
				return gamePath;
		}

		return null;
	}

	/// <summary>
	/// Gets the full path to the Half-Life installation.
	/// </summary>
	public static string? HalfLife()
	{
		return Game( "Half-Life" );
	}
}
