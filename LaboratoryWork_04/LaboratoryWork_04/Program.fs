// === Лабораторная работа 4. Объектно-ориентированное программирование (ООП) и интерфейсы === //
// Задача: создать иерархию классов и интерфейсов для своей предметной области 
// (класса 3-4, хотя бы один является наследником другого класса). Продемонстрировать работу.

// Предметная область - АТЕЛЬЕ

open System


// Вспомогательный тип. Статус заказа
type OrderStatus =
    | Pending
    | InProgress
    | Completed
    | Cancelled


// === Классы для предметной области. === //
// Базовый класс для одежды
type Clothing(name:string, basePrice:decimal, size:string, fabric:string) =
    // Автоматические свойства (get/set): чтение и запись.
    member val Name = name with get, set
    member val BasePrice = basePrice with get, set
    member val Size = size with get, set
    member val Fabric = fabric with get, set

    // Информационная строка о вещи, её можно переопределять в наследниках
    abstract member Info : unit -> string
    default this.Info() =
        sprintf "%s (размер %s, ткань %s, стоимость ткани %M" this.Name this.Size this.Fabric this.BasePrice

    // Для удобного вывода
    override this.ToString() = this.Info()


// Наследник: Платье
type Dress(name:string, basePrice:decimal, size:string, fabric:string, lengthCm:int) =
    inherit Clothing(name, basePrice, size, fabric)
    member val LenghtCm = lengthCm with get, set

    override this.Info() = 
        sprintf "Платье: %s, длина %d c, размер %s, ткань %s, стоимость ткани %M"
            this.Name this.LenghtCm this.Size this.Fabric this.BasePrice

            
// Наследник: Костюм
type Suit(name:string, basePrice:decimal, size:string, fabric:string, jacketsPieces:int) = 
    inherit Clothing(name, basePrice, size, fabric)
    member val JacketPieces = jacketsPieces with get, set

    override this.Info() = 
        sprintf "Костюм: %s, детали %d, размер %s, ткань %s, стоимость %M"
            this.Name this.JacketPieces this.Size this.Fabric this.BasePrice


// === Интерфейс услуг ателье === //
// IService - контракт для любой услуги (имя, метод расчёта, цены по вещи, описание услуги и длительность)
type IService =
    abstract member ServiceName : string
    abstract member GetPrice : Clothing -> decimal
    abstract member GetDescription : Clothing -> string
    abstract member EstimateDays : int


// Конкретные реализации услуг
// Пошив, где цена учитывает базовую ткань/базовую цену вещи и сложность (complexity -> увеличивает цену и длительность)
type Tailoring(serviceName:string, baseCost:decimal, complexity:int) =
    interface IService with
        member _.ServiceName = serviceName
        member _.EstimateDays = max 1 complexity
        member _.GetPrice (garment:Clothing) = 
            // Формула: цена ткани + фиксированная работа + процент от ткани
            let percent = 0.02M * decimal complexity
            garment.BasePrice + baseCost + (garment.BasePrice * percent)
        member _.GetDescription (garment:Clothing) = 
            sprintf "Пошив '%s' из %s (сложность %d)" garment.Name garment.Fabric complexity


// Подгонка - фиксированная цена, короткое время
type Alteration(fixedCost:decimal) =
    interface IService with
        member _.ServiceName = "Подгонка"
        member _.EstimateDays = 1
        member _.GetPrice (_:Clothing) = fixedCost
        member _.GetDescription (garment:Clothing) =
            sprintf "Подгонка %s" garment.Name


// === Реализация услуги === //
// OrderItem - связывает услугу и вещь. Класс, поскольку нужно поведение
type OrderItem(service:IService, clothing:Clothing) =
    // храним ссылку на интерфейс и вещь 
    member val Service : IService = service
    member val Clothing : Clothing = clothing

    // Цена и оценка дней вычисляется в момент создания
    member val Price : decimal = service.GetPrice clothing
    member val Days : int = service.EstimateDays

    override this.ToString() = 
        sprintf "%s | %s | Цена: %M | Дней: %d"
            this.Service.ServiceName (this.Clothing.Info()) this.Price this.Days


// Order - сам заказ клиена
type Order(customerName:string) =
    let id = Guid.NewGuid()
    let created = DateTime.Now
    let items = System.Collections.Generic.List<OrderItem>()
    let mutable status = OrderStatus.Pending

    member this.Id = id
    member this.CustomerName = customerName
    member this.Created = created
    member this.Status
        with get() = status
        and set v = status <- v

        /// Добавить позицию (услуг + вещь)
        member this.AddItem(item:OrderItem) = items.Add(item)

        /// Вернём копию списка позиций (без модификации внутренней коллекции)
        member this.Items() = items |> Seq.toList

        /// Суммарная цена заказа
        member this.TotalPrice() =
            items |> Seq.sumBy (fun it -> it.Price)

        /// Оценка общего времени (в днях) - суммируем дни всех позиций
        member this.EstimatedDays() = 
            items |> Seq.sumBy (fun it -> it.Days)

        /// Печать краткой сводки
        member this.PrintSummary() = 
            printfn "-------------------------------------------"
            printfn "Заказ: %A" this.Id
            printfn "Покупатель: %s" this.CustomerName
            printfn "Создано: %A" this.Created
            printfn "Статус заказа: %A" this.Status
            printfn "Предметы:"
            for it in items do
                printfn "  - %s" (it.ToString())

            printfn "Общая стоимость: %M" (this.TotalPrice())
            printfn "Расчётное время (дней): %d" (this.EstimatedDays())
            printfn "-------------------------------------------"


// === Менеджер заказов Atelier === //
type Atelier(name:string) =
    let orders = System.Collections.Generic.List<Order>()
    member this.Name = name

    // Создать новый заказ и вернуть его объект
    member this.CreateOrder(customer:string) = 
        let order = Order(customer)
        orders.Add(order)
        order

    // Поиск заказов пл клиенту
    member this.FindOrderByCustomer(customer:string) = 
        orders |> Seq.filter (fun order -> order.CustomerName = customer) |> Seq.toList


    // Общая выручка (по всем заказам)
    member this.TotalRevenue() = 
        orders |> Seq.sumBy (fun order -> order.TotalPrice())


    // Печать всех заказов
    member this.PrintAllOrders() =
        printfn "Ателье '%s' - всего заказов: %d" this.Name (orders.Count)
        for order in orders do
            order.PrintSummary()


[<EntryPoint>]
let main argv =
    // Создаём ателье
    let atelier = Atelier("Ткааанище")

    // Создание нескольких вещей (наследуемые классы)
    let dress1 = Dress("Вечернее платье", 5500.00M, "M", "шёлк", 120)
    let suit1 = Suit("Пиджак бизнесмена", 7300.00M, "L", "бархат", 2)
    let suit2 = Suit("Пиджак обычный", 4000.00M, "L", "шерсть", 3)


    // Создание услуг (применим полиморфизм через IService). Пошив и подгонка.
    let tailoringSuitService = Tailoring("Пошив костюма", 1000.00M, 5) :> IService
    let tailoringDressService = Tailoring("Пошив платья", 2000.00M, 6) :> IService

    let alteraionDressService = Alteration(500.00M) :> IService
    let alteraionSuitService = Alteration(300.00M) :> IService

    // Создаём заказ для клиента
    let orderAnna = atelier.CreateOrder("Anna")
    orderAnna.AddItem(OrderItem(tailoringDressService, dress1))
    orderAnna.AddItem(OrderItem(alteraionSuitService, dress1))
    orderAnna.AddItem(OrderItem(tailoringSuitService, suit2))
    orderAnna.Status <- OrderStatus.InProgress

    // Создаём ещё заказ для клиента Иван
    let orderIvan = atelier.CreateOrder("Ivan")
    orderIvan.AddItem(OrderItem(tailoringSuitService, suit1))
    orderIvan.AddItem(OrderItem(alteraionSuitService, suit1))
    orderIvan.Status <- OrderStatus.Pending


    // Печатаем все заказы
    atelier.PrintAllOrders()

    // Выведем суммарную выручку 
    printfn "Общая выручка ателье: %M" (atelier.TotalRevenue())


    // Демонстрация поиска заказов по клиенту
    let annaOrders = atelier.FindOrderByCustomer("Anna")
    printfn "\nЗаказы клиента Anna: %d" (List.length annaOrders)
    annaOrders |> List.iter (fun o -> o.PrintSummary())

    0
