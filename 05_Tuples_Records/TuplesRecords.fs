module TuplesRecords.Types

let point = (3, 4)

let (x, y) = point

type Person = {
    Name : string
    Age : int
}

let person = { Name = "Mitja"; Age = 18 }
let older = { person with Age = person.Age + 1 }

let run () =
    printfn " === 05 Tuples & Records === "
    printfn "Point: %A" point  
    printfn "Person: %A" person
    printfn "Person (older): %A" older
    