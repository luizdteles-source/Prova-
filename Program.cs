using _20_05_26;

// Aluno a= new Aluno();
// a.Nome="Luiz";
// a.Nota=8;
// a.Apresentar();


// Professor p= new Professor();
// p.Nome="Prof.X";
// p.Salario=4000;
// p.Apresentar();


// Diretor d=new Diretor();
// d.Nome="?Quem?";
// d.Salario=7000;
// d.Apresentar();
/////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////
// Gerente g = new Gerente();
// g.Nome = "O gerente";
// g.Salario = 5000;

// Desenvolvedor d = new Desenvolvedor();
// d.Nome = "o Desenvolvedor";
// d.Salario = 4000;

// Estagiario e = new Estagiario();
// e.Nome = "A Estagiaria";
// e.Salario = 1500;

// Console.WriteLine(g.Nome);
// Console.WriteLine("Bônus: R$" + g.CalcularBonus());
// Console.WriteLine();

// Console.WriteLine(d.Nome);
// Console.WriteLine("Bônus: R$" + d.CalcularBonus());
// Console.WriteLine();

// Console.WriteLine(e.Nome);
// Console.WriteLine("Bônus: R$" + e.CalcularBonus());
/////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////
// ContaCorrente cc = new ContaCorrente();
// cc.Numero = 1;
// cc.Titular = "Carlos";
// cc.Depositar(1000);
// cc.Sacar(100);

// Console.WriteLine($"Saldo Conta Corrente: {cc.VerSaldo()}");

// ContaPoupanca cp = new ContaPoupanca();

// cp.Depositar(500);
// cp.Render();
// Console.WriteLine($"Saldo Poupança: {cp.VerSaldo()}");
/////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////
Pedido p1 = new PedidoNormal();
Pedido p2 = new PedidoExpresso();
Pedido p3 = new PedidoInternacional();

Console.WriteLine($"Entrega Normal: R${p1.CalcularEntrega()}");
Console.WriteLine($"Entrega Expresso: R${p2.CalcularEntrega()}");
Console.WriteLine($"Entrega Internacional: R${p3.CalcularEntrega()}");


