# 🏨 Sistema de Hospedagem - LAB

## 📌 Descrição

Neste **LAB** foi proposto o desafio de construir um sistema para
gerenciamento de **reservas em um hotel**.

O sistema deve permitir:\
- Cadastrar hóspedes (`Pessoa`).\
- Definir suítes disponíveis (`Suíte`).\
- Realizar reservas (`Reserva`) associando hóspedes a uma suíte.\
- Calcular corretamente o valor da estadia, aplicando **desconto de
10%** em caso de reservas com duração superior a **10 dias**.

------------------------------------------------------------------------

## 🛠️ Estrutura do Sistema

### 🔹 Classe `Pessoa`

Representa o hóspede do hotel.\
**Atributos principais:**\
- `Nome`\
- `Idade`

### 🔹 Classe `Suíte`

Representa uma suíte do hotel.\
**Atributos principais:**\
- `TipoSuíte` (ex.: Standard, Luxo, Master)\
- `Capacidade` (quantidade máxima de hóspedes)\
- `ValorDiária`

### 🔹 Classe `Reserva`

Responsável por vincular hóspedes a uma suíte e calcular valores.\
**Atributos principais:**\
- `Hospedes` (lista de pessoas)\
- `Suite`\
- `DiasReservados`

**Métodos principais:**\
- `ObterQuantidadeHospedes()` → retorna o total de hóspedes da reserva.\
- `CalcularValorDiaria()` → retorna o valor total da reserva, aplicando
**10% de desconto** caso `DiasReservados > 10`.

------------------------------------------------------------------------

## ⚙️ Funcionalidades do Programa

✔️ Cadastrar hóspedes.\
✔️ Selecionar uma suíte.\
✔️ Criar uma reserva.\
✔️ Calcular e exibir:\
- Quantidade de hóspedes.\
- Valor total da reserva (com ou sem desconto).

------------------------------------------------------------------------

## 🚀 Como Executar

1.  Clone o repositório do projeto.\
2.  Abra no **Visual Studio Code** ou IDE de sua preferência.\
3.  Compile e execute o programa.\
4.  Interaja com o sistema cadastrando hóspedes, escolhendo uma suíte e
    realizando reservas.

------------------------------------------------------------------------

## 📖 Exemplo de Uso

``` csharp
// Criando hóspedes
var hospedes = new List<Pessoa>();
hospedes.Add(new Pessoa("João", 30));
hospedes.Add(new Pessoa("Maria", 28));

// Criando suíte
var suite = new Suite("Luxo", 2, 120);

// Criando reserva
var reserva = new Reserva(diasReservados: 12);
reserva.CadastrarSuite(suite);
reserva.CadastrarHospedes(hospedes);

// Exibindo resultados
Console.WriteLine($"Hóspedes: {reserva.ObterQuantidadeHospedes()}");
Console.WriteLine($"Valor da reserva: {reserva.CalcularValorDiaria()}");
```

**Saída esperada:**

    Hóspedes: 2  
    Valor da reserva: 1296  // (12 * 120) - 10% de desconto

------------------------------------------------------------------------

## 🧑‍💻 Autor

Desenvolvido como parte de um **desafio de LAB** para praticar conceitos
de **POO em C#**.
