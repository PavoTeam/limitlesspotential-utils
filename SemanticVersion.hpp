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

#pragma once

#include <charconv>
#include <compare>
#include <cstddef>
#include <stdexcept>
#include <string>
#include <string_view>
#include <system_error>
#include <type_traits>
#include <utility>

namespace Utils
{
/**
*   Represents a semantic version's major, minor, and patch components.
**/
class SemanticVersion final
{
public:
    constexpr SemanticVersion() noexcept = default;

    template <typename Major, typename Minor, typename Patch>
        requires ( std::is_integral_v<Major> && std::is_integral_v<Minor> && std::is_integral_v<Patch> &&
            !std::is_same_v<std::remove_cv_t<Major>, bool> &&
            !std::is_same_v<std::remove_cv_t<Minor>, bool> &&
            !std::is_same_v<std::remove_cv_t<Patch>, bool> )
    SemanticVersion( Major major, Minor minor, Patch patch )
        : m_Major( ToComponent( major ) )
        , m_Minor( ToComponent( minor ) )
        , m_Patch( ToComponent( patch ) )
    {
    }

    explicit SemanticVersion( std::string_view value, bool fill = false, std::string_view separator = "." )
    {
        if( !TryParse( value, *this, fill, separator ) )
            throw std::invalid_argument( "Invalid semantic version string" );
    }

    template <typename Component>
        requires ( std::is_integral_v<Component> && !std::is_same_v<std::remove_cv_t<Component>, bool> )
    constexpr void SetMajor( Component major )
    {
        m_Major = ToComponent( major );
    }

    template <typename Component>
        requires ( std::is_integral_v<Component> && !std::is_same_v<std::remove_cv_t<Component>, bool> )
    constexpr void SetMinor( Component minor )
    {
        m_Minor = ToComponent( minor );
    }

    template <typename Component>
        requires ( std::is_integral_v<Component> && !std::is_same_v<std::remove_cv_t<Component>, bool> )
    constexpr void SetPatch( Component patch )
    {
        m_Patch = ToComponent( patch );
    }

    [[nodiscard]] constexpr unsigned int Major() const noexcept
    {
        return m_Major;
    }

    [[nodiscard]] constexpr unsigned int Minor() const noexcept
    {
        return m_Minor;
    }

    [[nodiscard]] constexpr unsigned int Patch() const noexcept
    {
        return m_Patch;
    }

    [[nodiscard]] constexpr int Compare( const SemanticVersion& other ) const noexcept
    {
        if( *this < other )
            return -1;
        if( *this > other )
            return 1;
        return 0;
    }

    [[nodiscard]] std::string ToString( std::string_view separator = "." ) const
    {
        std::string result = std::to_string( m_Major );
        result.append( separator );
        result.append( std::to_string( m_Minor ) );
        result.append( separator );
        result.append( std::to_string( m_Patch ) );
        return result;
    }

    [[nodiscard]] static bool TryParse(
        std::string_view value,
        SemanticVersion& result,
        bool fill = false,
        std::string_view separator = "." ) noexcept
    {
        if( separator.empty() )
            return false;

        unsigned int components[3]{};
        std::size_t componentCount = 0;
        std::size_t start = 0;

        while( start <= value.size() )
        {
            if( componentCount == 3 )
                return false;

            const auto end = value.find( separator, start );
            const auto component = value.substr(
                start,
                end == std::string_view::npos ? std::string_view::npos : end - start );

            if( component.empty() || (component.size() > 1 && component.front() == '0') )
                return false;

            unsigned int parsedComponent = 0;
            const auto parseResult = std::from_chars(
                component.data(),
                component.data() + component.size(),
                parsedComponent );

            if( parseResult.ec != std::errc{} || parseResult.ptr != component.data() + component.size() )
                return false;

            components[componentCount++] = parsedComponent;

            if( end == std::string_view::npos )
                break;

            start = end + separator.size();
        }

        if( componentCount != 3 && (!fill || componentCount == 0) )
            return false;

        result = SemanticVersion( components[0], components[1], components[2] );
        return true;
    }

    [[nodiscard]] static SemanticVersion Parse(
        std::string_view value,
        bool fill = false,
        std::string_view separator = "." )
    {
        SemanticVersion result;
        if( !TryParse( value, result, fill, separator ) )
            throw std::invalid_argument( "Invalid semantic version string" );
        return result;
    }

    friend constexpr bool operator==( const SemanticVersion&, const SemanticVersion& ) noexcept = default;
    friend constexpr auto operator<=>( const SemanticVersion&, const SemanticVersion& ) noexcept = default;

private:
    template <typename Component>
        requires ( std::is_integral_v<Component> && !std::is_same_v<std::remove_cv_t<Component>, bool> )
    [[nodiscard]] static constexpr unsigned int ToComponent( Component value )
    {
        if constexpr( std::is_signed_v<Component> )
        {
            if( value < 0 )
                throw std::invalid_argument( "Semantic version components cannot be negative" );
        }

        if( !std::in_range<unsigned int>( value ) )
            throw std::out_of_range( "Semantic version component is too large" );

        return static_cast<unsigned int>( value );
    }

    unsigned int m_Major = 0;
    unsigned int m_Minor = 0;
    unsigned int m_Patch = 0;
};
}
