class Person {
	constructor(name, age) {
		this.name = name;
		this.age = age;
	}

	greeting() {
		if (this.age >= 18) return `Hello, ${this.name}`;
		return "Hi";
	}
}

const answer = 42;
