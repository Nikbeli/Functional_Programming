// === Лабораторная работа 3. Массивы и императивное программирование === //
// В массиве все элементы, стоящие после минимального, уменьшить на 10. 
// П, из массива A[5]: 3,2,1,5,6 должен получиться массив 3 2 1 -5 -4

// Императивное программирование в F#
// Задача: найти минимальный элемент массива, а затем все элементы после него уменьшить на 10


open System


// Функция ввода массива из консоли
let inputArray() =
    printfn "Введите элементы массива через пробелы:"
    Console.ReadLine().Split([|' '; '\t'|], StringSplitOptions.RemoveEmptyEntries)
    |> Array.map int


// Рекурсивная функция обработки массива
// array - исходный массив, idx - текущий индекс, minIndex - индекс минимального элемента, acc - список накопленных элементов
let rec processRecursive (array:int[]) idx minIndex acc =
    if idx = array.Length then
        acc |> List.rev |> List.toArray // доходим до конца -> переворачиваем и делаем массив
    else
        let current = array.[idx]
        // если индекс > минимального, то уменьшаем на 10
        let newValue = if idx > minIndex then current - 10 else current
        processRecursive array (idx+1) minIndex (newValue::acc)

[<EntryPoint>]
let main argv =
    // Чтение массива
    let array = inputArray()
    printfn "\nИсходный массив: %A" array

    // Находим минимальный элемент и его индекс
    let minValue = Array.min array
    let minIndex = Array.findIndex (fun x -> x = minValue) array
    printfn "\nМинимальный элемент: %d (индекс %d)" minValue minIndex

    // 1 способ. Императивное решение
    // Создадим копию массива, а дальше мутирующее действие <- Данные изменяются на месте
    let arrayImperative = Array.copy array
    for i = minIndex + 1 to arrayImperative.Length - 1 do
        arrayImperative.[i] <- arrayImperative.[i] - 10

    printfn "\nРезультат (императивный): %A" arrayImperative 


    
    // 2 способ. Функциональное решение через Array.mapi
    // Array.mapi принимает функцию (index -> element -> newElement) создаётся новый массив, где каждый элемент преобразован.
    // При этом старый массив не изменяется, нет мутаций, только преобразование, внутри вычисляются новые значения.
    // Отличие от Array.map, который обрабатывает только значение, mapi дополнительно передаёт индекс. Array.map же не знает индекс
    let arrayFunctional = 
        array 
        |> Array.mapi (fun i x ->
            if i > minIndex then x - 10
            else x)

    printfn "\nРезультат (функциональный mapi): %A" arrayFunctional


    // 3 способ. Рекурсивное решение (чистая рекурсивная обработка)
    // Строится новый массив через аккумулятор, который иммутабельный List, а после перевод в массив через List.rev |> List.toArray
    let arrayRecursive = processRecursive array 0 minIndex []
    printfn "\nРезультат (рекурсия): %A" arrayRecursive

    0
