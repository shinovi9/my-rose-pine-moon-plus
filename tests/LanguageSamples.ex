defmodule Person do
  defstruct [:name, :age]

  def greeting(%__MODULE__{name: name, age: age}) when age >= 18 do
    "Hello, #{name}"
  end

  def greeting(%__MODULE__{name: name}), do: "Hi, #{name}"
end
