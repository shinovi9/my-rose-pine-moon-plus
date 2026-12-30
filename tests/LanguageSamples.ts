interface Person {
	name: string;
	age: number;
}

class Guest implements Person {
	constructor(public name: string, public age: number) {}
}

const greeting = (person: Person): string =>
	person.age >= 18 ? `Hello, ${person.name}` : "Hi";
