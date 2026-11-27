Module Module1

    Sub Main()
        Dim n = 0
        Dim nSum = 0
        Dim nProduct = 1
        Console.WriteLine("Запишите все двузначные числа, \r\nкратные 3 и оканчивающиеся на 4.")
        Console.WriteLine("Найдите их сумму и произведение.")
        Console.WriteLine("Сколько таких чисел.")
        For i As Integer = 10 To 99
            Dim bIsTrue As Boolean = (i Mod 10 = 4 And i Mod 3 = 0)
            If (bIsTrue) Then
                Console.WriteLine("Число N {0} - {1}", (n + 1), i)
                nSum += i
                nProduct *= i
                n += 1
            End If
        Next i
        Console.WriteLine("Количество указанных чисел:{0}.", n)
        Console.WriteLine("Сумма указанных чисел равна:{0}.", nSum)
        Console.WriteLine("Произведение указанных чисел равно:{0}.", nProduct)
        Console.Read()
    End Sub

End Module
