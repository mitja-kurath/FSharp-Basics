module Grundkonzepte.Paradigmen

// IMPERATIV: WIE wird etwas gemacht
let sumImperative (numbers: int list) =
    let mutable total = 0
    for n in numbers do
        total <- total + n
    total
    
// DEKLARATIV: WAS soll berechnet werden
let sumDeclarative numbers =
    List.fold (fun acc x -> acc + x) 0 numbers
    
let run () =
    let numbers = [1; 2; 3; 4; 5]
    printfn "=== 01 Paradigmen ==="
    printfn "Imperativ: %d" (sumImperative numbers)
    printfn "Deklarativ: %d" (sumDeclarative numbers)