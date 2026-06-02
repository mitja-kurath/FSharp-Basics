module CurryingClosures.Currying

let multiply a b = a * b

let double = multiply 2
let triple = multiply 3

let applyDiscount discount price = price - (price * discount)

let tenPrecent = applyDiscount 0.10

let run () =
    printfn " === 04 Currying & Closures === "
    printfn "double %d: %d" 5 (double 5)
    printfn "triple %d: %d" 5 (triple 5)
    printfn "tenPercent %.1f: %.1f" 100.0 (tenPrecent 100.0)