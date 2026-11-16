# Sistema de Cadastro de Bandas

Aplicação acadêmica em C# Windows Forms para cadastrar, buscar, alterar e excluir bandas e gêneros musicais. A versão da Semana 14 usa um banco MariaDB hospedado no Alwaysdata.

## Executar o projeto

1. Clone o repositório e abra `SistemaCadastroModelo/SistemaCadastro.sln` no Visual Studio com a carga de trabalho **Desenvolvimento para desktop com .NET**.
2. Restaure os pacotes NuGet e compile. O projeto usa .NET Framework 4.7.2 e MySql.Data 26.10.0.
3. Pressione **F5**. A conexão remota já está configurada em [`Connection.cs:14`](https://github.com/luisferreiira/Atividades-Visuais/blob/c237acab6115596c207cbf8a69265c7c2e1d79c3/SistemaCadastroModelo/SistemaCadastro/Connection.cs#L14).
4. Entre no formulário de login com **usuário `root` e senha `1234`**.

Para baixar somente este projeto pelo Git:

```powershell
git clone --filter=blob:none --sparse https://github.com/luisferreiira/Atividades-Visuais.git
cd Atividades-Visuais
git sparse-checkout set SistemaCadastroModelo
cd SistemaCadastroModelo
```

### Banco online para demonstração

A Semana 14 pediu a hospedagem do banco em nuvem e indicou o Aiven. Desde 6 de novembro de 2026, o Aiven deixou de aceitar novas instâncias MySQL no plano gratuito. A hospedagem foi feita no plano gratuito do Alwaysdata, com MariaDB. A conexão com o banco remoto foi testada no projeto. [Comunicado do Aiven](https://aiven.io/changelog/507f8b1b-dd8f-4841-ac4a-940ac492b688) · [MariaDB no Alwaysdata](https://help.alwaysdata.com/en/docs/web-hosting/databases/mariadb/)

| Campo para HeidiSQL | Valor |
| --- | --- |
| Tipo de rede | MariaDB/MySQL (TCP/IP) |
| Servidor | `mysql-projetoluis.alwaysdata.net` |
| Porta | `3306` |
| Banco | `projetoluis_bandas` |
| Usuário do banco | `projetoluis_root` |
| Senha do banco | `root1234.` (inclui o ponto final) |

As credenciais acima são do banco de demonstração. A tabela `usuarios` guarda a conta de login do formulário, `root` / `1234`, com a senha em hash SHA-256.

O [script SQL completo](https://github.com/luisferreiira/Atividades-Visuais/blob/c237acab6115596c207cbf8a69265c7c2e1d79c3/SistemaCadastroModelo/sql_sistema_cadastro_bandas.sql) contém as tabelas `bandas`, `generos` e `usuarios`, dados de demonstração e as nove procedures. O banco online pode ser usado diretamente para avaliar o projeto. Para reproduzir o esquema em outra instância MariaDB, crie um banco vazio e ajuste `CREATE DATABASE` e `USE` para o nome permitido pelo provedor antes de importar. O script exportado usa collations do MariaDB e do MySQL. Use `utf8mb4_unicode_ci` nas tabelas `utf8mb4` se a instância de destino rejeitar a collation do script.

## Implementação por semana

Os links apontam para arquivos em commits fixos. [`ff270c2`](https://github.com/luisferreiira/Atividades-Visuais/commit/ff270c22aa4da67755cc559b49374f0512328427) foi o primeiro commit que colocou o código da pasta diretamente no repositório principal, em **1º de novembro de 2026**. [`4b1c9e0`](https://github.com/luisferreiira/Atividades-Visuais/commit/4b1c9e0c815f52b60601c81378309cb724f92994) acrescentou a versão documentada do SQL e o login de demonstração no mesmo dia. [`c237aca`](https://github.com/luisferreiira/Atividades-Visuais/commit/c237acab6115596c207cbf8a69265c7c2e1d79c3) registra a hospedagem online, a conclusão do CRUD de gêneros e os ajustes dos formulários.

### Semana 12 - EaD - Iniciando o Projeto Final C# Windows Forms

| Aula | Arquivo e função | Commit |
| --- | --- | --- |
| 1. Apresentação do projeto Windows Forms C# | [`SistemaCadastro.sln`](https://github.com/luisferreiira/Atividades-Visuais/blob/ff270c22aa4da67755cc559b49374f0512328427/SistemaCadastroModelo/SistemaCadastro.sln) abre a solução. [`Program.cs:15`](https://github.com/luisferreiira/Atividades-Visuais/blob/ff270c22aa4da67755cc559b49374f0512328427/SistemaCadastroModelo/SistemaCadastro/Program.cs#L15) (`Main`) inicia o aplicativo. | [`ff270c2`](https://github.com/luisferreiira/Atividades-Visuais/commit/ff270c22aa4da67755cc559b49374f0512328427) |
| 2. Clone Modelo e Criação do Banco | A solução está na pasta `SistemaCadastroModelo`. A versão inicial documentada do SQL [cria o banco](https://github.com/luisferreiira/Atividades-Visuais/blob/4b1c9e0c815f52b60601c81378309cb724f92994/SistemaCadastroModelo/sql_sistema_cadastro_bandas.sql#L19), [cria a tabela de bandas](https://github.com/luisferreiira/Atividades-Visuais/blob/4b1c9e0c815f52b60601c81378309cb724f92994/SistemaCadastroModelo/sql_sistema_cadastro_bandas.sql#L23) e [cria a tabela de gêneros](https://github.com/luisferreiira/Atividades-Visuais/blob/4b1c9e0c815f52b60601c81378309cb724f92994/SistemaCadastroModelo/sql_sistema_cadastro_bandas.sql#L42). | [`ff270c2`](https://github.com/luisferreiira/Atividades-Visuais/commit/ff270c22aa4da67755cc559b49374f0512328427) (solução), [`4b1c9e0`](https://github.com/luisferreiira/Atividades-Visuais/commit/4b1c9e0c815f52b60601c81378309cb724f92994) (SQL) |
| 3. Conectando com banco de dados Inserindo uma registro | [`Sistema.cs:157`](https://github.com/luisferreiira/Atividades-Visuais/blob/ff270c22aa4da67755cc559b49374f0512328427/SistemaCadastroModelo/SistemaCadastro/Sistema.cs#L157) (`BtnConfirmaCadastro_Click`) lê o formulário e chama [`Connection.cs:30`](https://github.com/luisferreiira/Atividades-Visuais/blob/ff270c22aa4da67755cc559b49374f0512328427/SistemaCadastroModelo/SistemaCadastro/Connection.cs#L30) (`insereBanda`), que executa [`sp_insereBanda`](https://github.com/luisferreiira/Atividades-Visuais/blob/4b1c9e0c815f52b60601c81378309cb724f92994/SistemaCadastroModelo/sql_sistema_cadastro_bandas.sql#L91). | [`ff270c2`](https://github.com/luisferreiira/Atividades-Visuais/commit/ff270c22aa4da67755cc559b49374f0512328427) (C#), [`4b1c9e0`](https://github.com/luisferreiira/Atividades-Visuais/commit/4b1c9e0c815f52b60601c81378309cb724f92994) (SQL) |

### Semana 13 - EaD - Projeto Final Parte 2

Os três itens abaixo já aparecem no commit de **1º de novembro**, antes do prazo de **11 de novembro** da Atividade 29. Os links da tabela mostram o código daquela data.

| Aula | Arquivo e função | Commit |
| --- | --- | --- |
| 4. Listagem registro do banco no combobox | [`Sistema.cs:56`](https://github.com/luisferreiira/Atividades-Visuais/blob/ff270c22aa4da67755cc559b49374f0512328427/SistemaCadastroModelo/SistemaCadastro/Sistema.cs#L56) (`listarCBGeneros`) carrega os gêneros e vincula nome e ID ao ComboBox, com os dados de [`sp_listaGeneros`](https://github.com/luisferreiira/Atividades-Visuais/blob/4b1c9e0c815f52b60601c81378309cb724f92994/SistemaCadastroModelo/sql_sistema_cadastro_bandas.sql#L135). | [`ff270c2`](https://github.com/luisferreiira/Atividades-Visuais/commit/ff270c22aa4da67755cc559b49374f0512328427) (C#), [`4b1c9e0`](https://github.com/luisferreiira/Atividades-Visuais/commit/4b1c9e0c815f52b60601c81378309cb724f92994) (SQL) |
| 5. Listagem e filtro de dados no grid | [`Sistema.cs:69`](https://github.com/luisferreiira/Atividades-Visuais/blob/ff270c22aa4da67755cc559b49374f0512328427/SistemaCadastroModelo/SistemaCadastro/Sistema.cs#L69) (`listarGridBandas`) carrega o grid com [`sp_listaBandas`](https://github.com/luisferreiira/Atividades-Visuais/blob/4b1c9e0c815f52b60601c81378309cb724f92994/SistemaCadastroModelo/sql_sistema_cadastro_bandas.sql#L119). [`Sistema.cs:77`](https://github.com/luisferreiira/Atividades-Visuais/blob/ff270c22aa4da67755cc559b49374f0512328427/SistemaCadastroModelo/SistemaCadastro/Sistema.cs#L77) (`txtBusca_TextChanged`) filtra pelo início do nome. | [`ff270c2`](https://github.com/luisferreiira/Atividades-Visuais/commit/ff270c22aa4da67755cc559b49374f0512328427) (C#), [`4b1c9e0`](https://github.com/luisferreiira/Atividades-Visuais/commit/4b1c9e0c815f52b60601c81378309cb724f92994) (SQL) |
| 6. Removendo um registro | [`Sistema.cs:84`](https://github.com/luisferreiira/Atividades-Visuais/blob/ff270c22aa4da67755cc559b49374f0512328427/SistemaCadastroModelo/SistemaCadastro/Sistema.cs#L84) (`btnRemoveBanda_Click`) pega o ID selecionado, pede confirmação e atualiza o grid após chamar [`sp_removeBanda`](https://github.com/luisferreiira/Atividades-Visuais/blob/4b1c9e0c815f52b60601c81378309cb724f92994/SistemaCadastroModelo/sql_sistema_cadastro_bandas.sql#L143) através de `Connection.deletaBanda`. | [`ff270c2`](https://github.com/luisferreiira/Atividades-Visuais/commit/ff270c22aa4da67755cc559b49374f0512328427) (C#), [`4b1c9e0`](https://github.com/luisferreiira/Atividades-Visuais/commit/4b1c9e0c815f52b60601c81378309cb724f92994) (SQL) |

### Semana 14 - EaD - Terceira parte do Projeto

| Aula ou requisito | Arquivo e função | Commit |
| --- | --- | --- |
| Hospedagem do banco na nuvem | [`Connection.cs:14`](https://github.com/luisferreiira/Atividades-Visuais/blob/c237acab6115596c207cbf8a69265c7c2e1d79c3/SistemaCadastroModelo/SistemaCadastro/Connection.cs#L14) configura o servidor remoto do Alwaysdata. [O script SQL](https://github.com/luisferreiira/Atividades-Visuais/blob/c237acab6115596c207cbf8a69265c7c2e1d79c3/SistemaCadastroModelo/sql_sistema_cadastro_bandas.sql#L20) contém o esquema exportado para `projetoluis_bandas`. | [`c237aca`](https://github.com/luisferreiira/Atividades-Visuais/commit/c237acab6115596c207cbf8a69265c7c2e1d79c3) |
| 7. Alterando um registro | [`Sistema.cs:107`](https://github.com/luisferreiira/Atividades-Visuais/blob/ff270c22aa4da67755cc559b49374f0512328427/SistemaCadastroModelo/SistemaCadastro/Sistema.cs#L107) (`btnAlterar_Click`) carrega a banda selecionada. [`Sistema.cs:123`](https://github.com/luisferreiira/Atividades-Visuais/blob/ff270c22aa4da67755cc559b49374f0512328427/SistemaCadastroModelo/SistemaCadastro/Sistema.cs#L123) (`btnConfirmaAlteracao_Click`) grava a alteração através de `Connection.alteraBanda` e [`sp_alteraBanda`](https://github.com/luisferreiira/Atividades-Visuais/blob/4b1c9e0c815f52b60601c81378309cb724f92994/SistemaCadastroModelo/sql_sistema_cadastro_bandas.sql#L61). A [versão atual do botão de confirmação](https://github.com/luisferreiira/Atividades-Visuais/blob/c237acab6115596c207cbf8a69265c7c2e1d79c3/SistemaCadastroModelo/SistemaCadastro/Sistema.cs#L123) limpa a edição e volta à aba **Buscar** após salvar. | [`ff270c2`](https://github.com/luisferreiira/Atividades-Visuais/commit/ff270c22aa4da67755cc559b49374f0512328427) (C# inicial), [`4b1c9e0`](https://github.com/luisferreiira/Atividades-Visuais/commit/4b1c9e0c815f52b60601c81378309cb724f92994) (SQL), [`c237aca`](https://github.com/luisferreiira/Atividades-Visuais/commit/c237acab6115596c207cbf8a69265c7c2e1d79c3) (ajuste) |
| 8. Cadastro de Generos Criando novo Formulário | O cadastro inicial já estava em [`FormAddGenero.cs:52`](https://github.com/luisferreiira/Atividades-Visuais/blob/ff270c22aa4da67755cc559b49374f0512328427/SistemaCadastroModelo/SistemaCadastro/FormAddGenero.cs#L52) (`BtnCadastrarGenero_Click`). O CRUD foi concluído com [`listarGridGeneros`](https://github.com/luisferreiira/Atividades-Visuais/blob/c237acab6115596c207cbf8a69265c7c2e1d79c3/SistemaCadastroModelo/SistemaCadastro/FormAddGenero.cs#L26), [`txtBusca_TextChanged`](https://github.com/luisferreiira/Atividades-Visuais/blob/c237acab6115596c207cbf8a69265c7c2e1d79c3/SistemaCadastroModelo/SistemaCadastro/FormAddGenero.cs#L41), [`btnConfirmaAlteracao_Click`](https://github.com/luisferreiira/Atividades-Visuais/blob/c237acab6115596c207cbf8a69265c7c2e1d79c3/SistemaCadastroModelo/SistemaCadastro/FormAddGenero.cs#L87) e [`btnRemoveGenero_Click`](https://github.com/luisferreiira/Atividades-Visuais/blob/c237acab6115596c207cbf8a69265c7c2e1d79c3/SistemaCadastroModelo/SistemaCadastro/FormAddGenero.cs#L111), além de [`sp_alteraGenero`](https://github.com/luisferreiira/Atividades-Visuais/blob/c237acab6115596c207cbf8a69265c7c2e1d79c3/SistemaCadastroModelo/sql_sistema_cadastro_bandas.sql#L87) e [`sp_removeGenero`](https://github.com/luisferreiira/Atividades-Visuais/blob/c237acab6115596c207cbf8a69265c7c2e1d79c3/SistemaCadastroModelo/sql_sistema_cadastro_bandas.sql#L173). | [`ff270c2`](https://github.com/luisferreiira/Atividades-Visuais/commit/ff270c22aa4da67755cc559b49374f0512328427) (cadastro inicial), [`c237aca`](https://github.com/luisferreiira/Atividades-Visuais/commit/c237acab6115596c207cbf8a69265c7c2e1d79c3) (CRUD completo) |
| 9. Formulário de login Windows Forms C# - User e Senha estáticos | [`Program.cs:15`](https://github.com/luisferreiira/Atividades-Visuais/blob/ff270c22aa4da67755cc559b49374f0512328427/SistemaCadastroModelo/SistemaCadastro/Program.cs#L15) inicia o `FormLogin`. [`FormLogin.cs:30`](https://github.com/luisferreiira/Atividades-Visuais/blob/ff270c22aa4da67755cc559b49374f0512328427/SistemaCadastroModelo/SistemaCadastro/FormLogin.cs#L30) (`btnEntrar_Click`) lê os campos e encaminha a validação ao banco. A conta de demonstração está no [registro inicial de `usuarios`](https://github.com/luisferreiira/Atividades-Visuais/blob/4b1c9e0c815f52b60601c81378309cb724f92994/SistemaCadastroModelo/sql_sistema_cadastro_bandas.sql#L158). | [`ff270c2`](https://github.com/luisferreiira/Atividades-Visuais/commit/ff270c22aa4da67755cc559b49374f0512328427) (formulário), [`4b1c9e0`](https://github.com/luisferreiira/Atividades-Visuais/commit/4b1c9e0c815f52b60601c81378309cb724f92994) (conta de demonstração) |
| 10. Formulário de Login Windows Forms C# - Acesso banco de dados MySQL | [`Connection.cs:169`](https://github.com/luisferreiira/Atividades-Visuais/blob/ff270c22aa4da67755cc559b49374f0512328427/SistemaCadastroModelo/SistemaCadastro/Connection.cs#L169) (`verificaLogin`) usa [`Biblioteca.makeHash`](https://github.com/luisferreiira/Atividades-Visuais/blob/ff270c22aa4da67755cc559b49374f0512328427/SistemaCadastroModelo/SistemaCadastro/Biblioteca.cs#L12) para gerar o SHA-256 e chama [`sp_consultaLogin`](https://github.com/luisferreiira/Atividades-Visuais/blob/4b1c9e0c815f52b60601c81378309cb724f92994/SistemaCadastroModelo/sql_sistema_cadastro_bandas.sql#L80). | [`ff270c2`](https://github.com/luisferreiira/Atividades-Visuais/commit/ff270c22aa4da67755cc559b49374f0512328427) (C#), [`4b1c9e0`](https://github.com/luisferreiira/Atividades-Visuais/commit/4b1c9e0c815f52b60601c81378309cb724f92994) (SQL) |

Na versão atual, [`bntAddGenero_Click`](https://github.com/luisferreiira/Atividades-Visuais/blob/c237acab6115596c207cbf8a69265c7c2e1d79c3/SistemaCadastroModelo/SistemaCadastro/Sistema.cs#L150) mantém o formulário principal aberto ao fechar a janela de gêneros e atualiza os dados. [`BtnConfirmaCadastro_Click`](https://github.com/luisferreiira/Atividades-Visuais/blob/c237acab6115596c207cbf8a69265c7c2e1d79c3/SistemaCadastroModelo/SistemaCadastro/Sistema.cs#L176) exibe a confirmação de cadastro de banda.

## Como testar no formulário

1. Entre com o login de demonstração.
2. Cadastre uma banda informando nome, integrantes, ranking e gênero.
3. Na aba **Buscar**, filtre pelo início do nome, selecione a banda e teste a alteração e a exclusão com um registro de demonstração criado por você.
4. Abra a janela de gêneros. Cadastre um gênero, localize-o na aba **Buscar**, altere o nome e exclua-o se ele estiver sem bandas vinculadas. Ao fechar a janela, confira a atualização dos ComboBoxes.
