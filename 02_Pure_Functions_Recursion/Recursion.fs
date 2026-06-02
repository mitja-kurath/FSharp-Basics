module PureFunctions_Recursion.Recursion

let rec sumList list =
    match list with
    | [] -> 0
    | head :: tail -> head + sumList tail
    
let rec countEvens list =
    match list with
    | [] -> 0
    | head :: tail when head % 2 = 0 -> 1 + countEvens tail
    | head :: tail -> 0 + countEvens tail
    
let rec factorial n =
    match n with
    | 0 -> 1
    | _ -> n * factorial (n - 1)
    
let run () =
    let numbers = [1; 2; 3; 4; 5]
    let evenNumbers = [1; 2; 3; 4; 6] 
    printfn "=== 02 Rekursion ==="
    printfn "Summe: %d" (sumList numbers)
    printfn "Evens: %d" (countEvens evenNumbers)
    printfn "Faktorial: %d" (factorial 5)