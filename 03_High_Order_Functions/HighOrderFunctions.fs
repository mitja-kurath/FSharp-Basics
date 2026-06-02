module High_Order_Functions.HOF

let numbers = [1; 2; 3; 4; 5]
let doubled = List.map (fun x -> x * 2 ) numbers
let filtered = List.filter (fun x -> x > 3) numbers
let sum = List.fold (fun acc x -> acc + x) 0 numbers


let run () =
    printfn "=== 03 High Order Functions ==="
    printfn "Doubled: %A" (doubled)
    printfn "Filtered: %A" (filtered)
    printfn "Sum: %d" (sum)