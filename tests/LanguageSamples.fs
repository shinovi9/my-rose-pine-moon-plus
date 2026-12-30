module LanguageSamples

type Person =
    { Name: string
      Age: int }

let greeting (person: Person) =
    if person.Age >= 18 then
        $"Hello, {person.Name}"
    else
        "Hi"
