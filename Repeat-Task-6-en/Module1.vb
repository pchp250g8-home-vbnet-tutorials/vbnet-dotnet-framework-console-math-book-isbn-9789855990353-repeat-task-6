Module Module1

    Sub Main()
        Dim n = 0
        Dim nSum = 0
        Dim nProduct = 1
        Console.WriteLine("Write down all two-digit numbers that are multiples of 3 and end in 4.")
        Console.WriteLine("Find their sum and their product. How many such numbers are there?")
        For i As Integer = 10 To 99
            Dim bIsTrue As Boolean = (i Mod 10 = 4 And i Mod 3 = 0)
            If (bIsTrue) Then
                Console.WriteLine("Number N {0} - {1}", (n + 1), i)
                nSum += i
                nProduct *= i
                n += 1
            End If
        Next i
        Console.WriteLine("The number of specified values is:{0}", n)
        Console.WriteLine("The sum of the given numbers is equal to:{0}", nSum)
        Console.WriteLine("The product of the given numbers is equal to:{0}", nProduct)
        Console.Read()
    End Sub

End Module
