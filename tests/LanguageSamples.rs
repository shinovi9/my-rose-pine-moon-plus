struct Person {
	name: String,
	age: u32,
}

impl Person {
	fn greeting(&self) -> String {
		if self.age >= 18 {
			format!("Hello, {}", self.name)
		} else {
			String::from("Hi")
		}
	}
}
