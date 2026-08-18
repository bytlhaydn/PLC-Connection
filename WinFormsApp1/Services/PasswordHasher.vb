Imports System.Security.Cryptography

''' <summary>
''' Salted PBKDF2 password hashing for User accounts. Every call to Hash()
''' generates a fresh random salt, so two users with the same password never
''' produce the same PasswordHash - Verify() re-derives the hash from the
''' supplied password and the stored salt and compares in constant time.
''' Nothing here ever stores or logs a plaintext password.
''' </summary>
Public Class PasswordHasher

    Private Const SaltSizeBytes As Integer = 16
    Private Const HashSizeBytes As Integer = 32
    Private Const Iterations As Integer = 100000

    Public Shared Function Hash(password As String) As (Hash As String, Salt As String)

        Dim saltBytes As Byte() = RandomNumberGenerator.GetBytes(SaltSizeBytes)

        Dim hashBytes As Byte() = Rfc2898DeriveBytes.Pbkdf2(password, saltBytes, Iterations, HashAlgorithmName.SHA256, HashSizeBytes)

        Return (Convert.ToBase64String(hashBytes), Convert.ToBase64String(saltBytes))

    End Function

    Public Shared Function Verify(password As String, storedHash As String, storedSalt As String) As Boolean

        Try

            Dim saltBytes As Byte() = Convert.FromBase64String(storedSalt)
            Dim expectedHashBytes As Byte() = Convert.FromBase64String(storedHash)

            Dim actualHashBytes As Byte() = Rfc2898DeriveBytes.Pbkdf2(password, saltBytes, Iterations, HashAlgorithmName.SHA256, expectedHashBytes.Length)

            Return CryptographicOperations.FixedTimeEquals(actualHashBytes, expectedHashBytes)

        Catch ex As Exception

            LoggingService.Instance.LogError($"Password verification failed: {ex.Message}", "PasswordHasher")
            Return False

        End Try

    End Function

End Class
