// === Лабораторная работа 5. === //
// Задача: для массива текстовых файлов в парадигме параллельного программирования нужно определить количество
// каждой из согласных и сформировать единый выходной файл


open System
open System.IO
open System.Threading.Tasks


// Согласные буквы русского алфавита
let russianConsonants = 
    set ['б'; 'в'; 'г'; 'д'; 'ж'; 'з'; 'й'; 'к'; 'л'; 'м'; 
         'н'; 'п'; 'р'; 'с'; 'т'; 'ф'; 'х'; 'ц'; 'ч'; 'ш'; 'щ']

// Согласные буквы английского алфавита
let englishConsonats = 
    set ['b'; 'c'; 'd'; 'f'; 'g'; 'h'; 'j'; 'k'; 'l'; 'm'; 
         'n'; 'p'; 'q'; 'r'; 's'; 't'; 'v'; 'w'; 'x'; 'y'; 'z']


// Функция для подсчёта согласных в тексте
let countConsonants (text:string) =
    // Обработаем и начнём подсчёт согласных кириллицы
    // Приведём в нижний регистр, отфильтруем только согласные и подсчитаем частоту каждой буквы
    let russianCounts =
        text
        |> Seq.map Char.ToLower
        |> Seq.filter russianConsonants.Contains
        |> Seq.countBy id           // Создаёт пары (буква, количество)
        |> Map.ofSeq

    // Обработаем и подсчитаем согласные латиницы
    let englishCounts =
        text
        |> Seq.map Char.ToLower
        |> Seq.filter englishConsonats.Contains
        |> Seq.countBy id
        |> Map.ofSeq

    russianCounts, englishCounts


// Функция для обработки одного файла
let processFile (filePath: string) = 
    if File.Exists(filePath) then
        let text = File.ReadAllText(filePath)
        let russian, english = countConsonants text
        filePath, russian, english
    else
        failwith $"Файл не найден: {filePath}"


[<EntryPoint>]
let main argv =
    // Папка с файлами
    let folderPath = @"C://Users/nikbe/Downloads/файлы"
    let outputFile = Path.Combine(folderPath, "result.txt")


    if Directory.Exists(folderPath) then
        // Получаем все .txt файлы в папке
        let files = Directory.GetFiles(folderPath, "*.txt")


        // Параллельно обрабатываем все файлы
        let results =
            files
            |> Array.Parallel.map processFile

        // Формируем текст отчёта
        let report = 
            results
            |> Array.map (fun (file, russian, english) ->
                let russianTotal = russian |> Seq.sumBy (fun kv -> kv.Value)
                let englishTotal = english |> Seq.sumBy (fun kv -> kv.Value)
                let total = russianTotal + englishTotal

                let russianStr =
                    russian |> Seq.map (fun kv -> sprintf "%c : %d" kv.Key kv.Value) |> String.concat "; \n"
                let englishStr =
                    english |> Seq.map (fun kv -> sprintf "%c : %d" kv.Key kv.Value) |> String.concat "; \n"

                sprintf "Файл: %s\nРусские:\n%s\nАнглийские:\n%s\n\nВсего русских согласных:%d\nВсего английских согласных:%d\nИТОГО: %d\n---------------------------"
                    (Path.GetFileName(file)) russianStr englishStr russianTotal englishTotal total
            )
            |> String.concat "\n\n"
    
        // Подсчёт общего количества кириллицы
        let totalRussianAll =
            results
            |> Array.sumBy (fun (_, russianMap, _) -> 
                russianMap |> Seq.sumBy (fun kv -> kv.Value))

        // Подсчёт общего количества латиницы
        let totalEnglishAll =
            results
            |> Array.sumBy (fun (_, _, englishMap) -> 
                englishMap |> Seq.sumBy (fun kv -> kv.Value))

        let totalAll = totalRussianAll + totalEnglishAll

        // Сводка в конце
        let summary = 
            sprintf "\n\n ОБЩАЯ СТАТИСТИКА ПО ВСЕМ ФАЙЛАМ:\nРусские согласные: %d\nАнглийские согласные: %d\nВСЕГО: %d"
                totalRussianAll totalEnglishAll totalAll

        let fullReport = report + summary
        // Сохраняем в единый выходной файл
        File.WriteAllText(outputFile, fullReport)

        printfn "Обработка завершена. Результат сохранён в %s" outputFile
    else
        printfn "Папка %s не найдена!" folderPath

    0 
