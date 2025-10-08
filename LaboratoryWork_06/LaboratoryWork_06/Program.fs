open System
open System.Drawing
open System.Drawing.Imaging
open System.Drawing.Drawing2D


// === Генерация L-системы ===
let applyRule (c: char) =
    match c with
    | 'F' -> "F-F--F-F"
    | other -> string other

let nextIteration (input: string) =
    input |> Seq.map applyRule |> String.concat ""

let generateLSystem (axiom: string) (iterations: int) =
    let rec loop current i =
        if i = 0 then current
        else loop (nextIteration current) (i - 1)
    loop axiom iterations

// === Визуализация в PNG
let drawSystemToPNG (axiom: string) (iterations: int) (filename: string) =
    let commands = generateLSystem axiom iterations
    printf "Рендер итерации %d в файл %s (длина: %d" iterations filename commands.Length

    let width, height = 1200, 1200
    let bitmap = new Bitmap(width, height)
    use graphics = Graphics.FromImage(bitmap)
    graphics.Clear(Color.White)
    graphics.SmoothingMode <- SmoothingMode.AntiAlias

    // Начальная позиция - центр
    let mutable x = float width / 2.0
    let mutable y = float height / 2.0
    let mutable angle = 0.0 // градусы (0 поворот вправо)
    let angleStep = 450.0

    // Масштаб: уменьшаем шаг с каждой итерацией
    let baseStep = 400.0
    let stepSize = baseStep / (3.0 ** float iterations) // 3 - шаг уменьшаем по логике, правило удлиняет в 4 сегмента

    use pen = new Pen(Color.Black, 1.2f)

    for cmd in commands do
        match cmd with
        | 'F' ->
            let rad = angle * Math.PI / 180.0
            let newX = x + stepSize * cos rad
            let newY = y - stepSize * sin rad // Минус, так как Y в графике растёт вниз
            graphics.DrawLine(pen, float32 x, float32 y, float32 newX, float32 newY)
            x <- newX
            y <- newY
        | '+' -> angle <- (angle + angleStep) % 360.0
        | '-' -> angle <- (angle - angleStep) % 360.0
        | _ -> ()

    bitmap.Save(filename, ImageFormat.Png)
    printfn "Сохранено и слава Богу %s" filename


// === Консольный рендер (с углом 90°) ===
let renderToConsole (commands: string) =
    let width = 100
    let height = 50
    let startX, startY = width / 2, height / 2
    let mutable x, y = startX, startY
    let mutable dir = 3 // 0=вверх, 1=вправо, 2=вниз, 3=влево
    let canvas = Array2D.create height width ' '

    // Поставим стартовую точку
    if y >= 0 && y < height && x >= 0 && x < width then
        canvas.[y, x] <- '*'

    for c in commands do
        match c with
        | 'F' ->
            // Двигаемся в зависимости от направления
            match dir with
            | 0 -> y <- y - 1  // вверх
            | 1 -> x <- x + 1  // вправо
            | 2 -> y <- y + 1  // вниз
            | 3 -> x <- x - 1  // влево
            | _ -> ()
            // Ограничиваем границы
            x <- max 0 (min (width - 1) x)
            y <- max 0 (min (height - 1) y)
            canvas.[y, x] <- '*'
        | '+' -> dir <- (dir + 1) % 4   // поворот направо (+90°)
        | '-' -> dir <- (dir + 3) % 4   // поворот налево (-90° ≡ +270°)
        | _ -> ()

    // Выводим канву
    for row in 0 .. height - 1 do
        let line = String(canvas.[row, 0 .. width - 1])
        printfn "%s" line

[<EntryPoint>]
let main argv =
    let axiom = "-FF+FF+FF-"
    let iterations = 5 // ← меняйте это значение

    printfn "=== L-система ==="
    printfn "Аксиома: %s" axiom
    printfn "Правило: F -> F-F--F-F"
    printfn "Угол поворота: 90°"
    printfn "Запрошено итераций: %d\n" iterations

    let finalResult =
        if iterations = 0 then
            printfn "Итерация 0:\n%s" axiom
            axiom
        else
            let mutable current = axiom
            for i in 1 .. iterations do
                current <- nextIteration current
                printfn "Итерация %d (длина: %d):" i current.Length
                if current.Length <= 200 then
                    printfn "%s" current
                else
                    printfn "%s..." (current.Substring(0, 197))
                printfn "" // пустая строка для разделения
            current

    // === Рендер в консоль ===
    printfn "=== Рендер в консоль (угол = 90°) для итерации %d ===" iterations
    renderToConsole finalResult

    // === Рендер в PNG ===
    let pngFile = sprintf "lsystem_iter_%d.png" iterations
    drawSystemToPNG axiom iterations pngFile

    printfn "\nГотово. Нажмите любую клавишу..."
    Console.ReadKey() |> ignore
    0