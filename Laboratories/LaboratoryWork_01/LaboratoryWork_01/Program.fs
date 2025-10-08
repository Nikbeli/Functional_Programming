// Лабораторная 1. Основы функционального программирования
// Задача: Для всех чисел от 1 до 100 найти разницу между суммой их квадратов и квадрата их суммы, используя функции высших порядков. 

// Используем let только для связывания значений, они не меняются. Применяем имутабельные коллекции List, которые
// возвращают новый список и применяем функции высшего порядка (map, sumBy, fold), избегая циклы с изменяемыми счётчиками.



// Универсальная функция. Функция для вычисления разницы между суммой квадратов и квадратом суммы
let calculateDifference n = 
    let numbers = [1..n]
    let sumOfSquares = numbers |> List.map (fun x -> x * x) |> List.sum
    let squareOfSum = numbers |> List.sum |> (fun x -> x * x)
    squareOfSum - sumOfSquares


let square x = x * x

[<EntryPoint>]
let main argv =
    // Первым способом считаем прямолинейно по одному. Используя sumBy / sum
    // Диапазон чисел от 1 до 100
    let numbers = [1.. 100]

    // Сумма квадратов (List.sumBy square - считаем сумму квадратов)
    let sumOfSquares = numbers |> List.sumBy square 

    // Квадрат суммы (List.sum |> square - сначала берём сумму, потом возводим в квадрат)
    let squareOfSum = numbers |> List.sum |> square 

    // Разница    
    let difference = squareOfSum - sumOfSquares

    printf "1 способ: Разница между квадратом суммы и суммой квадратов чисел от 1 до 100: %d" difference
   
    // 2 способ использование. fold - (свёртка) функция-аккумулятор, сворачивает весь список в 1 итоговое значение.
    // fold с парами (сумма, сумма квадратов). Последовательно применяя функцию ко всем элементам
    let result = 
        [1..100]
        |> List.map (fun x -> (x, x * x)) // пары (число, квадрат)
        |> List.fold (fun (sum, sumSq) (num, sq) -> (sum + num, sumSq + sq)) (0, 0)
        |> fun (sum, sumSq) -> sum * sum - sumSq

    printf "\n2 способ: Результат (через fold): %d\n" result

    // Отобразим подсчёты отдельных функций. Сумма чисел
    let sum = [1..100] |> List.sum

    printfn "\n--- Детальный расчёт ---" 
    printfn "\nСумма чисел: %d" sum
    printfn "Сумма квадратов: %d" sumOfSquares
    printfn "Квадрат суммы: %d" squareOfSum
    printfn "Разница: %d" difference

    // Используем общую функцию, которая реализована выше
    printfn "\nДемонстрация подсчёта для разных диапазонов:"
    printfn "Для 1-10: %d" (calculateDifference 10)
    printfn "Для 1-50: %d" (calculateDifference 50)
    printfn "Для 1-100: %d" (calculateDifference 100)

    0
