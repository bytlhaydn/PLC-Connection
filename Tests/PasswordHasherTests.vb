Imports Xunit

Public Class PasswordHasherTests

    <Fact>
    Public Sub Verify_CorrectPassword_ReturnsTrue()

        Dim result = PasswordHasher.Hash("Correct-Horse-Battery-Staple1!")

        Assert.True(PasswordHasher.Verify("Correct-Horse-Battery-Staple1!", result.Hash, result.Salt))

    End Sub

    <Fact>
    Public Sub Verify_WrongPassword_ReturnsFalse()

        Dim result = PasswordHasher.Hash("Correct-Horse-Battery-Staple1!")

        Assert.False(PasswordHasher.Verify("wrong-password", result.Hash, result.Salt))

    End Sub

    <Fact>
    Public Sub Hash_SamePasswordTwice_ProducesDifferentHashAndSalt()

        ' Every Hash() call draws a fresh random salt - two users with the
        ' same password must never produce the same stored hash, otherwise
        ' a database leak would reveal which accounts share a password.
        Dim first = PasswordHasher.Hash("SamePassword123!")
        Dim second = PasswordHasher.Hash("SamePassword123!")

        Assert.NotEqual(first.Salt, second.Salt)
        Assert.NotEqual(first.Hash, second.Hash)

    End Sub

    <Fact>
    Public Sub Verify_TamperedHash_ReturnsFalse()

        Dim result = PasswordHasher.Hash("Correct-Horse-Battery-Staple1!")
        Dim tamperedHash As String = PasswordHasher.Hash("a-completely-different-password").Hash

        Assert.False(PasswordHasher.Verify("Correct-Horse-Battery-Staple1!", tamperedHash, result.Salt))

    End Sub

    <Fact>
    Public Sub Verify_MalformedStoredData_ReturnsFalseInsteadOfThrowing()

        ' storedHash/storedSalt ultimately come from the Users table - a
        ' corrupted row must fail closed (login rejected), never crash the
        ' login form with an unhandled FormatException from Convert.FromBase64String.
        Assert.False(PasswordHasher.Verify("anything", "not-valid-base64!!!", "also-not-base64!!!"))

    End Sub

End Class
