
using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace Mediatron.SourceGenerators.Utilities;

/// <summary>
/// Generates deterministic, compact, and case-insensitive-safe hint names
/// for generated request and notification source files.
/// </summary>
internal static class HintNameGenerator
{
    private const string GlobalPrefix = "global::";
    private const int MaxEncodedNameLength = 48;

    public static string CreateRequestHintName(string requestType) => CreateHintName(requestType, "Mediator.Request");

    public static string CreateNotificationHintName(string notificationType) => CreateHintName(notificationType, "Mediator.Notification");

    private static string CreateHintName(string type, string prefix)
    {
        string typeName = RemoveGlobalPrefix(type);

        string simpleTypeName = GetSimpleTypeName(typeName);

        string encodedName = EncodeTypeName(simpleTypeName);

        string hash = ComputeHash(typeName);

        return $"{prefix}.{encodedName}.{hash}.g.cs";
    }

    private static string RemoveGlobalPrefix(string typeName)
    {
        if (typeName.StartsWith(GlobalPrefix, StringComparison.Ordinal))
        {
            return typeName.Substring(GlobalPrefix.Length);
        }

        return typeName;
    }

    private static string GetSimpleTypeName(string typeName)
    {
        int separatorIndex = typeName.LastIndexOf('.');

        if (separatorIndex < 0)
        {
            return typeName;
        }

        return typeName.Substring(separatorIndex + 1);
    }

    private static string EncodeTypeName(string typeName)
    {
        StringBuilder builder = new();

        foreach (char character in typeName)
        {
            bool isSupported = IsSupportedCharacter(character);

            int encodedLength = isSupported ? 1 : 6;

            if (builder.Length + encodedLength > MaxEncodedNameLength)
            {
                break;
            }

            if (isSupported)
            {
                _ = builder.Append(character);

                continue;
            }

            AppendEncodedCharacter(builder, character);
        }

        return builder.ToString();
    }

    private static bool IsSupportedCharacter(char character)
    {
        return character is (>= 'a' and <= 'z') or
                            (>= 'A' and <= 'Z') or
                            (>= '0' and <= '9') or '.';
    }

    private static void AppendEncodedCharacter(
        StringBuilder builder,
        char character)
    {
        _ = builder.Append('_');

        _ = builder.Append(
            ((int)character).ToString("X4", CultureInfo.InvariantCulture));

        _ = builder.Append('_');
    }

    private static string ComputeHash(string typeName)
    {
        using SHA256 sha256 = SHA256.Create();

        byte[] input = Encoding.UTF8.GetBytes(typeName);

        byte[] hash = sha256.ComputeHash(input);

        StringBuilder builder = new(hash.Length * 2);

        foreach (byte value in hash)
        {
            _ = builder.Append(value.ToString("x2", CultureInfo.InvariantCulture));
        }

        return builder.ToString();
    }
}





//using System.Globalization;
//using System.Security.Cryptography;
//using System.Text;

//namespace Mediatron.SourceGenerators.Utilities;

///// <summary>
///// Generates deterministic and case-insensitive-safe hint names
///// for generated request and notification source files.
///// </summary>
//internal static class HintNameGenerator
//{
//    private const string GlobalPrefix = "global::";

//    public static string CreateRequestHintName(string requestType) => CreateHintName(requestType, "Mediator");

//    public static string CreateNotificationHintName(string notificationType) => CreateHintName(notificationType, "Mediator.Notification");

//    private static string CreateHintName(string type, string prefix)
//    {
//        string typeName = RemoveGlobalPrefix(type);

//        string encodedName = EncodeTypeName(typeName);

//        string hash = ComputeHash(typeName);

//        return $"{prefix}.{encodedName}.{hash}.g.cs";
//    }

//    private static string RemoveGlobalPrefix(string typeName)
//    {
//        if (typeName.StartsWith(GlobalPrefix, StringComparison.Ordinal))
//        {
//            return typeName.Substring(GlobalPrefix.Length);
//        }

//        return typeName;
//    }

//    private static string EncodeTypeName(string typeName)
//    {
//        StringBuilder builder = new();

//        foreach (char character in typeName)
//        {
//            if (IsSupportedCharacter(character))
//            {
//                _ = builder.Append(character);

//                continue;
//            }

//            AppendEncodedCharacter(builder, character);
//        }

//        return builder.ToString();
//    }

//    private static bool IsSupportedCharacter(char character)
//    {
//        return character is (>= 'a' and <= 'z') or
//                            (>= 'A' and <= 'Z') or
//                            (>= '0' and <= '9') or '.';
//    }

//    private static void AppendEncodedCharacter(
//        StringBuilder builder,
//        char character)
//    {
//        _ = builder.Append('_');

//        _ = builder.Append(
//            ((int)character).ToString("X4", CultureInfo.InvariantCulture));

//        _ = builder.Append('_');
//    }

//    private static string ComputeHash(string typeName)
//    {
//        using SHA256 sha256 = SHA256.Create();

//        byte[] input = Encoding.UTF8.GetBytes(typeName);

//        byte[] hash = sha256.ComputeHash(input);

//        StringBuilder builder = new(hash.Length * 2);

//        foreach (byte value in hash)
//        {
//            _ = builder.Append(value.ToString("x2", CultureInfo.InvariantCulture));
//        }

//        return builder.ToString();
//    }
//}