let ChatBot = {
    urls: {
        test: "http://localhost:8000/end_point",
        chatBot: "http://localhost:8000/chatbot"
    },

    buttons: {
        openChat: $("#openChatButton"),
        closeChat: $("#closeChatButton"),

        initialize: () => {
            let openChat = ChatBot.buttons.openChat;
            let closeChat = ChatBot.buttons.closeChat;
            let chat = ChatBot.chat;

            openChat.off("click").on("click", () => {
                chat.form.css("display", "block");
                openChat.addClass("hidden");
                closeChat.removeClass("hidden");
            });

            closeChat.off("click").on("click", () => {
                chat.form.css("display", "none");
                openChat.removeClass("hidden");
                closeChat.addClass("hidden");
            });
        }
    },

    chat: {
        form: $("#chatForm"),
        textBox: $("#chatTextBox"),
        messages: $("#chatMessages"),
        sendButton: $("#sendChat"),

        functions: {
            messageChatBot: (message) => {
                $.ajax({
                    type: "GET",
                    url: ChatBot.urls.chatBot,
                    data: {
                        message: message
                    },
                    success: (response) => {
                        ChatBot.chat.functions.botResponse(response, false);
                    },
                    error: (xhr, ajaxOptions, thrownError) => {
                        let errMessage = thrownError != "" ?
                            thrownError :
                            "Failed to communicate with chatbot. Please report to the dev. Thank you.";
                        ChatBot.chat.functions.botResponse(errMessage, true);
                    }
                });
            },

            buildMessageToDisplay: (buildMessageParams) => {
                let chatMessages = ChatBot.chat.messages;
                let chatMessagePill = $("<div>").clone();
                let messageContent = $("<span>").clone();

                chatMessagePill.addClass("col-md-12 chat-message-pill");
                messageContent.addClass("badge chat-message");

                if (buildMessageParams.isBot && buildMessageParams.error) {
                    messageContent.addClass("text-bg-danger");
                } else if (buildMessageParams.isBot) {
                    messageContent.addClass("text-bg-secondary");
                } else {
                    messageContent.addClass("user-message text-bg-primary");
                }

                messageContent.html(buildMessageParams.message);
                chatMessagePill.append(messageContent);
                chatMessages.append(chatMessagePill);

                let chatMessagesElement = document.getElementById(chatMessages.attr("id"));
                chatMessagesElement.scrollTop = chatMessagesElement.scrollHeight;
            },

            sendMessage: () => {
                let textBox = ChatBot.chat.textBox;
                let messageToSend = textBox.val();

                if (messageToSend != "") {
                    let buildMessageParams = {
                        isBot: false,
                        message: messageToSend,
                        error: null
                    };
                    
                    ChatBot.chat.functions.buildMessageToDisplay(buildMessageParams);
                    ChatBot.chat.functions.messageChatBot(messageToSend);
                    textBox.val("");
                }
            },

            botResponse: (response, error) => {
                let buildMessageParams = {
                    isBot: true,
                    message: response,
                    error: error
                };

                ChatBot.chat.functions.buildMessageToDisplay(buildMessageParams);
            }
        },

        initialize: () => {
            let input = ChatBot.chat;

            input.textBox.keypress((e) => { 
                var key = e.which;
                let enterKey = 13;
                if (key === enterKey) {
                    input.sendButton.click();
                    return false;  
                }
            });

            input.sendButton.on("click", () => {
                ChatBot.chat.functions.sendMessage();
            });
        }
    },

    initialize: () => {
        ChatBot.buttons.initialize();
        ChatBot.chat.initialize();
    }
};

$(() => ChatBot.initialize());