// === Лабораторная работа 2. Последовательности === //
// Для текстового файла определить количество каждой из согласных
// Для работы необходим текстовый файл МБ 5-10 для создания последовательности.

// Применяем let, чтобы исключить изменяемость данных, применим функции обработки коллекций, исключим циклы.


open System
open System.IO


// Согласные буквы русского алфавита
let russianConsonants = 
    set ['б'; 'в'; 'г'; 'д'; 'ж'; 'з'; 'й'; 'к'; 'л'; 'м'; 
         'н'; 'п'; 'р'; 'с'; 'т'; 'ф'; 'х'; 'ц'; 'ч'; 'ш'; 'щ']

// Согласные буквы английского алфавита
let englishConsonats = 
    set ['b'; 'c'; 'd'; 'f'; 'g'; 'h'; 'j'; 'k'; 'l'; 'm'; 
         'n'; 'p'; 'q'; 'r'; 's'; 't'; 'v'; 'w'; 'x'; 'y'; 'z']


[<EntryPoint>]
let main argv =
    // Путь к файлу (.txt)
    let filePath = "C:/Users/nikbe/Downloads/файлы/Peace and War.txt";

    if File.Exists(filePath) then
        // Читаем весь файл как последовательность символов
        let text = File.ReadAllText(filePath)

        // Обработаем и начнём подсчёт согласных кириллицы
        // Приведём в нижний регистр, отфильтруем только согласные и подсчитаем частоту каждой буквы, после отсортируем по буквам
        let russianCounts =
            text
            |> Seq.map Char.ToLower
            |> Seq.filter russianConsonants.Contains
            |> Seq.countBy id           // Создаёт пары (буква, количество)
            |> Seq.sortBy fst
            |> Seq.toList

        // Выводим каждый символ (кириллица согласные)
        printfn "Частота согласных кириллицы:"
        russianCounts |> List.iter (fun (c, count) -> printfn "%c : %d" c count)

        let totalRussian = russianCounts |> List.sumBy snd
        printf "\nВсего согласных кириллицы: %d" totalRussian

        // Обработаем и подсчитаем согласные латиницы
        let englishCounts =
            text
            |> Seq.map Char.ToLower
            |> Seq.filter englishConsonats.Contains
            |> Seq.countBy id
            |> Seq.sortBy fst
            |> Seq.toList

        // Выводим каждый символ (латиницы согласные)
        printfn "\n\n\nЧастота согласных латиницы"
        englishCounts |> List.iter (fun (c, count) -> printfn "%c : %d" c count)

        let totalEnglish = englishCounts |> List.sumBy snd
        printf "\nВсего согласных латиницы: %d" totalEnglish


        // Общая сумма
        printfn "\n\nВсего согласных (рус+англ): %d" (totalRussian + totalEnglish)
    else
        printfn "Файл %s не найден!" filePath

    0 
