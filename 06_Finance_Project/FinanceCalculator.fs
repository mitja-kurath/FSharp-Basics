module FinanceProject.Calculator

type TransactionType =
    | Income
    | Expense

type Transaction = {
    Description : string
    Amount : float
    Type: TransactionType
}

let transactions = [
    { Description = "Handy Abo Sunrise"; Amount = 67.42; Type = Expense }
    { Description = "Lohn GOOGLE"; Amount = 669.67; Type = Income }
    { Description = "Übertragung auf Sparkonto"; Amount = 420.00; Type = Expense }
]

let totalIncome (ts: Transaction list) =
    ts
    |> List.filter (fun t -> t.Type = Income)
    |> List.sumBy (fun t -> t.Amount)
    
let totalExpenses (ts: Transaction list) =
    ts
    |> List.filter (fun t -> t.Type = Expense)
    |> List.sumBy (fun t -> t.Amount)
    
let balance (ts: Transaction list) =
    totalIncome ts - totalExpenses ts
    
let largestExpense (ts: Transaction list ) =
    ts
    |> List.filter (fun t -> t.Type = Expense)
    |> List.maxBy (fun t -> t.Amount)
    
let run () =
    printfn  " === 06 Finance Project === "
    printfn "Total Income: %A" (totalIncome transactions)
    printfn "Total Expenses: %A" (totalExpenses transactions)
    printfn "Balance: %A" (balance transactions)
    printfn "Largest Expense: %A" (largestExpense transactions) 