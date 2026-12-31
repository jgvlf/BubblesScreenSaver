[English](README.md) · **Português (Brasil)**

# BubblesScreenSaver — Bolhas para Windows

O **Bubble** inicia o protetor original do Windows sobre a área de trabalho após **5 minutos sem usar o mouse ou o teclado**. Para sair das bolhas, mova o mouse ou pressione uma tecla. O monitor continua ativo para o próximo período de inatividade.

O Agendador de Tarefas inicia o programa no logon. O Bubble mede o tempo desde a última entrada na sessão usando [GetLastInputInfo](https://learn.microsoft.com/windows/win32/api/winuser/nf-winuser-getlastinputinfo), independentemente do uso de CPU ou disco. Por isso, as bolhas também podem aparecer durante vídeos e apresentações.

> [!IMPORTANT]
> O conteúdo da tela permanece visível. O Bubble não bloqueia a sessão. Use **Win + L** para proteger o computador ao se afastar.

## Instalar

Você precisa do Windows 10 ou 11 com .NET Framework 4.x e `%WINDIR%\System32\Bubbles.scr`. O protetor faz parte do Windows. O projeto já inclui o monitor compilado.

1. No GitHub, selecione **Code → Download ZIP** e extraia o conteúdo em uma pasta permanente, por exemplo, `C:\Scripts\ScreenSaver`.
2. Confira se [Bubble.exe](exe/Bubble.exe) e [Tempo.txt](exe/Tempo.txt) estão juntos em `C:\Scripts\ScreenSaver\exe`.
3. Para evitar que o protetor convencional cubra a área de trabalho com fundo preto, pressione **Win + R**, execute `control desk.cpl,,@screensaver`, escolha **(Nenhum)** e clique em **Aplicar**. Se você depende do protetor para bloquear a sessão, preserve essa proteção.
4. Em **Configurações → Sistema → Energia e bateria**, confira se a tela permanece ligada e o computador ativo por mais tempo que o intervalo escolhido.

## Executar e testar

Abra `exe\Bubble.exe` com um clique duplo. O programa roda em segundo plano, sem abrir janela. Você pode confirmar a execução na aba **Detalhes** do Gerenciador de Tarefas.

Para testar rapidamente, salve apenas `10` em `exe\Tempo.txt` e aguarde cerca de 10 segundos sem tocar no mouse ou no teclado. As bolhas devem aparecer sobre a área de trabalho. Mova o mouse para sair e restaure `300` para voltar aos 5 minutos.

## Iniciar automaticamente com a tarefa XML

Se você iniciou o teste manual, encerre **Bubble.exe** no Gerenciador de Tarefas antes de executar a tarefa. O programa permite uma única instância por sessão.

1. Pressione **Win + R**, digite `taskschd.msc` e pressione **Enter**.
2. Selecione **Biblioteca do Agendador de Tarefas → Importar Tarefa…** e abra o arquivo `.xml` exportado para o projeto. Se a tarefa já existir, abra **Propriedades** para atualizá-la.
3. Revise os campos abaixo antes de salvar. O XML pode conter a conta e os caminhos do computador de origem.

| Aba | Configuração |
| --- | --- |
| Geral | Selecione sua conta e **Executar somente quando o usuário estiver conectado**. Deixe os privilégios elevados desmarcados. |
| Disparadores | Selecione **Ao fazer logon** para sua conta e mantenha o disparador habilitado. |
| Ações | Confira se a única ação inicia `C:\Scripts\ScreenSaver\exe\Bubble.exe` sem argumentos. Ajuste o caminho e o campo **Iniciar em**, se preenchido, conforme a pasta escolhida. |
| Condições | Desmarque a condição de ociosidade. Para usar na bateria, desmarque também as restrições de alimentação. |
| Configurações | Permita execução sob demanda, desmarque o limite de duração e escolha **Não iniciar uma nova instância**. |

Clique em **OK**. Para começar agora, clique com o botão direito na tarefa e escolha **Executar**. O estado **Em execução** indica que o monitor está ativo. **Pronto** indica que a tarefa aguarda o próximo disparo.

Se você não tiver o XML, escolha **Criar Tarefa…**, dê o nome `Bubbles Screensaver` e use as mesmas configurações da tabela.

## Personalizar o tempo

Abra [exe/Tempo.txt](exe/Tempo.txt) e salve apenas um número inteiro de **1 a 86400**, em segundos. O monitor relê o arquivo a cada dois segundos enquanto aguarda. A mudança dispensa reiniciar o programa ou editar a tarefa.

| Intervalo | Conteúdo de Tempo.txt |
| --- | ---: |
| 10 segundos | `10` |
| 1 minuto | `60` |
| **5 minutos (padrão do projeto)** | **`300`** |
| 15 minutos | `900` |
| 30 minutos | `1800` |

Se o arquivo estiver ausente ou inválido, o programa mantém o último valor válido. Se ainda não tiver lido nenhum valor válido desde a inicialização, usa 60 segundos.

## Solução de problemas

- **As bolhas não aparecem.** Teste `%WINDIR%\System32\Bubbles.scr /s` em **Win + R**. Se funcionar, confira a conta, o caminho da tarefa e o processo `Bubble.exe`.
- **O fundo fica preto.** Verifique se o protetor convencional continua desativado e se a tarefa inicia `Bubble.exe` na sessão conectada.
- **O intervalo não muda.** Confira se o arquivo se chama `Tempo.txt`, sem extensão duplicada, e está ao lado do executável em uso.

## Desinstalar

Encerre e exclua a tarefa. Se iniciou o monitor manualmente, encerre `Bubble.exe` no Gerenciador de Tarefas. Remova a pasta do projeto e restaure suas preferências de proteção de tela e energia.

## Compilar e contribuir

O código está em [src/Bubble.cs](src/Bubble.cs). Encerre o monitor antes de recompilar. No Windows de 64 bits com o compilador do .NET Framework disponível, abra o PowerShell na raiz do projeto e execute:

```powershell
& "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /target:winexe /optimize+ /out:exe\Bubble.exe src\Bubble.cs
```

Para relatar um problema, abra uma *issue* com a versão do Windows, o intervalo usado, o modo de inicialização e os passos para reproduzir. Antes de compartilhar um XML exportado, remova identificadores pessoais, como nome do computador, usuário e SID.

Para propor uma alteração, crie uma branch no seu fork e envie um *pull request* descrevendo a mudança e os testes realizados. Verifique dois ciclos de ativação, a mudança de intervalo com o monitor aberto e o início automático após o logon.
