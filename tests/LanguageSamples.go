package main

type Person struct {
	Name string
	Age  int
}

func greeting(person Person) string {
	if person.Age >= 18 {
		return "Hello, " + person.Name
	}
	return "Hi, " + person.Name
}

func main() {
	_ = greeting(Person{Name: "Ada", Age: 36})
}
