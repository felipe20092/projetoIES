using projetoIES;

Console.WriteLine("Instituições de Ensino");

Instituicao instituicao1, instituicao2, instituicao3; //Identificador do objeto
instituicao1 = new Instituicao(); //Instanciação do objeto
instituicao2 = new Instituicao(); //Instanciação do objeto
instituicao3 = new Instituicao(); //Instanciação do objeto

instituicao1.nome = "Universidade Federal de Minas Gerais - UFMG";
instituicao2.nome = "Universidade Federal de Ouro Preto - UFOP";
instituicao3.nome = "Universidade Federal do Rio de Janeiro - UFRJ";

instituicao1.endereco = "AV. Pres. Antônio Carlos";
instituicao2.endereco = "Morro do Cruzeiro, Ouro Preto";
instituicao3.endereco = "Av. Pedro Calmon, Rio de Janeiro - RJ ";


Console.WriteLine("no objeto instituiçao1, o nome é: " + instituicao1.nome);
Console.WriteLine("no objeto instituiçao1, o endereço é: " + instituicao1.endereco);

Console.WriteLine("no objeto instituiçao2, o nome é: " + instituicao2.nome);
Console.WriteLine("no objeto instituiçao2, o endereço é: " + instituicao2.endereco);

Console.WriteLine("no objeto instituiçao3, o nome é: " + instituicao3.nome);
Console.WriteLine("no objeto instituiçao3, o endereço é: " + instituicao3.endereco);



