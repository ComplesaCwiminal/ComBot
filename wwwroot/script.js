var logOut = "Bot Log.txt";
var username = "";
var password = "";
var channelType = "";
var prevLoadedMessageUser = "";

var pageLoaded = false;
var canSendMessages = true;
var inDMchannel = false;

var selectedServer = -1;
var selectedChannel = -1;
var selectedUser = -1;

var messagesToGrab = 150;

var channelListener;
var selectedChannelButton;

var goBackToLogViewAfterCommand = true;

var sha256 = function sha256(ascii) {
    function rightRotate(value, amount) {
        return (value >>> amount) | (value << (32 - amount));
    };

    var mathPow = Math.pow;
    var maxWord = mathPow(2, 32);
    var lengthProperty = 'length'
    var i, j; // Used as a counter across the whole file
    var result = ''

    var words = [];
    var asciiBitLength = ascii[lengthProperty] * 8;

    //* caching results is optional - remove/add slash from front of this line to toggle
    // Initial hash value: first 32 bits of the fractional parts of the square roots of the first 8 primes
    // (we actually calculate the first 64, but extra values are just ignored)
    var hash = sha256.h = sha256.h || [];
    // Round constants: first 32 bits of the fractional parts of the cube roots of the first 64 primes
    var k = sha256.k = sha256.k || [];
    var primeCounter = k[lengthProperty];
    /*/
    var hash = [], k = [];
    var primeCounter = 0;
    //*/

    var isComposite = {};
    for (var candidate = 2; primeCounter < 64; candidate++) {
        if (!isComposite[candidate]) {
            for (i = 0; i < 313; i += candidate) {
                isComposite[i] = candidate;
            }
            hash[primeCounter] = (mathPow(candidate, .5) * maxWord) | 0;
            k[primeCounter++] = (mathPow(candidate, 1 / 3) * maxWord) | 0;
        }
    }

    ascii += '\x80' // Append Ƈ' bit (plus zero padding)
    while (ascii[lengthProperty] % 64 - 56) ascii += '\x00' // More zero padding
    for (i = 0; i < ascii[lengthProperty]; i++) {
        j = ascii.charCodeAt(i);
        if (j >> 8) return; // ASCII check: only accept characters in range 0-255
        words[i >> 2] |= j << ((3 - i) % 4) * 8;
    }
    words[words[lengthProperty]] = ((asciiBitLength / maxWord) | 0);
    words[words[lengthProperty]] = (asciiBitLength)

    // process each chunk
    for (j = 0; j < words[lengthProperty];) {
        var w = words.slice(j, j += 16); // The message is expanded into 64 words as part of the iteration
        var oldHash = hash;
        // This is now the undefinedworking hash", often labelled as variables a...g
        // (we have to truncate as well, otherwise extra entries at the end accumulate
        hash = hash.slice(0, 8);

        for (i = 0; i < 64; i++) {
            var i2 = i + j;
            // Expand the message into 64 words
            // Used below if 
            var w15 = w[i - 15], w2 = w[i - 2];

            // Iterate
            var a = hash[0], e = hash[4];
            var temp1 = hash[7]
                + (rightRotate(e, 6) ^ rightRotate(e, 11) ^ rightRotate(e, 25)) // S1
                + ((e & hash[5]) ^ ((~e) & hash[6])) // ch
                + k[i]
                // Expand the message schedule if needed
                + (w[i] = (i < 16) ? w[i] : (
                    w[i - 16]
                    + (rightRotate(w15, 7) ^ rightRotate(w15, 18) ^ (w15 >>> 3)) // s0
                    + w[i - 7]
                    + (rightRotate(w2, 17) ^ rightRotate(w2, 19) ^ (w2 >>> 10)) // s1
                ) | 0
                );
            // This is only used once, so *could* be moved below, but it only saves 4 bytes and makes things unreadble
            var temp2 = (rightRotate(a, 2) ^ rightRotate(a, 13) ^ rightRotate(a, 22)) // S0
                + ((a & hash[1]) ^ (a & hash[2]) ^ (hash[1] & hash[2])); // maj

            hash = [(temp1 + temp2) | 0].concat(hash); // We don't bother trimming off the extra ones, they're harmless as long as we're truncating when we do the slice()
            hash[4] = (hash[4] + temp1) | 0;
        }

        for (i = 0; i < 8; i++) {
            hash[i] = (hash[i] + oldHash[i]) | 0;
        }
    }

    for (i = 0; i < 8; i++) {
        for (j = 3; j + 1; j--) {
            var b = (hash[i] >> (j * 8)) & 255;
            result += ((b < 16) ? 0 : '') + b.toString(16);
        }
    }
    return result;
};

window.onload = function () {
    messageLog = document.getElementById("messageLog");
    messageInput = document.getElementById("messageInput");
    ServerBar = document.getElementById("channelSelector");
    UserBar = document.getElementById("usersBox");
    ChatWindow = document.getElementById("chatBox");
    CommandWindow = document.getElementById("commandBox");
    siteContents = document.getElementById("theContent");
    pwContents = document.getElementById("pwInput");
    UsernameContents = document.getElementById("userNameInput");
    pgBlocker = document.getElementById("pageBlocker");
    pageLoaded = true;
    messageInput.onkeydown = (ev) => {
        if (ev.key == "Enter") {
            sendMessage();
        }
    }
};

var dmsOpen = false;
var connected = false;
var safeToToggle = true;
var navbarOpen = true;
var socket;
var audioSocket;

var scheme = document.location.protocol === "https:" ? "wss" : "ws";
var port = document.location.port ? (":" + document.location.port) : "";

var connectionUrl = scheme + "://" + document.location.hostname + port + "/terminal/";
var audioStreamUrl = scheme + "://" + document.location.hostname + port + "/stream"

// Objects to pay attention to
var messageLog;
var messageInput;
var ServerBar;
var UserBar;

// Get the root element
var r = document.querySelector(':root');

//A panel that can be used as a popup
function OpenPanel(title, headeroptionsexposed = true, sizeX = "100px", sizeY = "100px") {
    let Panel = document.createElement("div");
    let Header = document.createElement("div");
    let HeaderText = document.createElement("p");

    HeaderText.innerText = title;

    Header.appendChild(HeaderText);

    if (headeroptionsexposed) {
        // Define the buttons and containers
        let HeaderButtonContainer = document.createElement("div");
        let HeaderMinimize = document.createElement("button");
        let HeaderMaximize = document.createElement("button");
        let HeaderClose = document.createElement("button");


        // Set the class so we can use icons
        HeaderMaximize.className = "material-symbols-outlined";
        HeaderMinimize.className = "material-symbols-outlined";
        HeaderClose.className = "material-symbols-outlined";

        // Populate the header buttons with icons
        HeaderMinimize.innerText = "Minimize";
        HeaderMaximize.innerText = "Maximize";
        HeaderClose.innerText = "Close";

        HeaderButtonContainer.className = "PanelButtonContainer";

        // Append them into the container
        HeaderButtonContainer.appendChild(HeaderMinimize);
        HeaderButtonContainer.appendChild(HeaderMaximize);
        HeaderButtonContainer.appendChild(HeaderClose);

        // Put the container in the the header
        Header.appendChild(HeaderButtonContainer);

    }

    Panel.className = "Panel";
    Header.className = "PanelHeader";

    Header.id = Panel.id + "Header";
    Panel.appendChild(Header);
    siteContents.appendChild(Panel);

    dragElement(Panel);
    return Panel;
}

function OpenSettingsPanel() {
    var settingsPanel = document.createElement("div");
    var settingsHeader = document.createElement("div");
    var settingsHeaderText = document.createElement("p");
    var settingsHeaderButtonContainer = document.createElement("div");
    var settingsHeaderButtonMinimize = document.createElement("button");
    var settingsHeaderButtonMaximize = document.createElement("button");
    var settingsHeaderButtonClose = document.createElement("button");
    

    settingsPanel.className = "Panel";
    settingsHeader.className = "PanelHeader";
    settingsHeader.id = "SettingsPanelHeader";

    settingsHeaderText.innerText = "Settings";
    settingsHeaderButtonMinimize.innerText = "_";
    settingsHeaderButtonMaximize.innerText = "+";
    settingsHeaderButtonClose.innerText = "Close";
    siteContents.appendChild(settingsPanel);
    settingsPanel.appendChild(settingsHeader);
    settingsHeader.appendChild(settingsHeaderText);
    settingsHeader.appendChild(settingsHeaderButtonContainer);
    settingsHeaderButtonContainer.appendChild(settingsHeaderButtonMinimize);
    settingsHeaderButtonContainer.appendChild(settingsHeaderButtonMaximize);
    settingsHeaderButtonContainer.appendChild(settingsHeaderButtonClose);
    dragElement(settingsPanel);
    
}

function dragElement(elmnt) {
    var pos1 = 0, pos2 = 0, pos3 = 0, pos4 = 0;
    if (document.getElementById(elmnt.id + "Header")) {
        /* if present, the header is where you move the DIV from:*/
        document.getElementById(elmnt.id + "Header").onmousedown = dragMouseDown;
    } else {
        /* otherwise, move the DIV from anywhere inside the DIV:*/
        elmnt.onmousedown = dragMouseDown;
    }

    function dragMouseDown(e) {
        e = e || window.event;
        e.preventDefault();
        // get the mouse cursor position at startup:
        pos3 = e.clientX;
        pos4 = e.clientY;
        document.onmouseup = closeDragElement;
        // call a function whenever the cursor moves:
        document.onmousemove = elementDrag;
    }

    function elementDrag(e) {
        e = e || window.event;
        e.preventDefault();
        // calculate the new cursor position:
        pos1 = pos3 - e.clientX;
        pos2 = pos4 - e.clientY;
        pos3 = e.clientX;
        pos4 = e.clientY;
        // set the element's new position:
        elmnt.style.top = (elmnt.offsetTop - pos2) + "px";
        elmnt.style.left = (elmnt.offsetLeft - pos1) + "px";
    }

    function closeDragElement() {
        /* stop moving when mouse button is released:*/
        document.onmouseup = null;
        document.onmousemove = null;
    }
}

function setToChatView() {
    ChatWindow.style.display = "flex";
    CommandWindow.style.display = "none";
}

function setToCommandView() {
    ChatWindow.style.display = "none";
    CommandWindow.style.display = "flex";
    while (commandBox.firstChild) {
        commandBox.removeChild(commandBox.lastChild);
    }
    sendSocketMessage("commandRequest");

}

function toggleNavbar() {
  if(navbarOpen) {
  document.getElementById("aNavbar").className = "navbarClosed";
    navbarOpen = false;
  } else {
    document.getElementById("aNavbar").className = "navbarOpen";
    navbarOpen = true;
  }
}

function toggleConnection() {
  if(safeToToggle) {
    if(connected) {
      disconnect();
    } else {
      connect();
    }
  } else {
    console.log("It is unsafe to toggle the connection status, please wait a few seconds.");
  }
}

function login() {
    pwContents = document.getElementById("pwInput");
    UsernameContents = document.getElementById("userNameInput");
    password = sha256(pwContents.value);
    username = UsernameContents.value.toLowerCase();

    let ms = 1000 * 60;

    console.log(password);
    console.log(username);

    console.log(sha256(password + username));

    connect();

}

function connect() {

    if (pageLoaded) {

        let date = new Date();

        connectionUrl = scheme + "://" + document.location.hostname + port + "/terminal/" + date.toISOString();

        safeToToggle = false;

        console.log("Connecting...");

        socket = new WebSocket(connectionUrl);

        console.log("Made a new webSocket using the value " + connectionUrl);

        socket.onopen = function (event) {

            connected = true;

            updateState();

            createDMButton();

            var message = "Socket Connected.";

            socket.send(sha256(password + username));

            sendSocketMessage("echo " + message);
            sendSocketMessage("userRequest");
            sendSocketMessage("guildRequest");

            socket.onmessage = function (event) {

                getMessage(event.data);

            };

            socket.onclose = function (event) {
                
                updateState();

            };

        }

        var cummer = "wss://localhost:3880/intercom/recv/1258710456663805953"
        var yummers = new WebSocket(cummer);
    }
}

function sendSocketMessage(message) {
    socket.send((new Date()).toISOString());
    socket.send(message);
}

function disconnect(code = 1000, reason = "Closing from client") {

    updateState();

    // Safe disconnection
    socket.close(code, reason);

    updateState();

}

let ts = true;
// gets a message from the server
// Will be marked with M:, U:, or S:, to denote whether is is a log message, a user, or a server

function getMessage(msgBody) {
    if (pgBlocker.style.display != "none" || window.getComputedStyle(pgBlocker).display != "none") {
        pgBlocker.setAttribute('style', 'display:none');
    }

    if (!ts) {
        ts = !ts;
        console.log("Got message " + msgBody + ".");
        switch (msgBody.slice(0, 2)) {
            // boring message, has no styling, and is therefore given none.
            case "M:":
                createMessage(msgBody.slice(2));
                break;
            //user
            case "U:": // User recieved
                console.log("User Recieved");
                if (!dmsOpen) {
                    createUserBlock(msgBody.slice(2));
                } else {
                    createChannelbutton(msgBody.slice(2));
                }
                break;
            //channel
            case "C:":
                console.log("Server channel Recieved");
                if (selectedServer != -1) {
                    var channelValues = JSON.parse(msgBody.slice(2));
                    createChannelbutton(channelValues);
                }
                break;
            // server
            case "S:":
                console.log("Server (guild) Recieved");
                if (selectedServer == -1) {
                    createServer(msgBody.slice(2));
                }
                break;
            // rich message
            case "R:":
                console.log("Message Recieved");
                createRichMessage(msgBody.slice(2));
                break;
            // command Data
            case "D:":
                console.log("Command Data Recieved");
                var commandValues = JSON.parse(msgBody.slice(2));
                createCommandbuttons(commandValues);
                break;
        }
    } else {
        ts = !ts;
        console.log("Got ts " + msgBody + ".");
        var tsData = new Date(Date.parse(msgBody));
        var time = new Date();
        var leniance = 300; // the amount of seconds data is allowed to be late
        console.log(tsData.toString());
        // if the sent time is greater than the current time minus leniancy
        if (time.getSeconds() - leniance < tsData.getSeconds()) {
            // in order to avoid false positives in the event that the timestamp is sent in the future
            if (tsData.getSeconds() <= time.getSeconds()) {
                // If we get here we are all good to go!
                return;
            } else {
                console.log("The packet was sent in the future?");
                disconnect(3000, "Packet contained invalid timestamp");
            }

        }

    }
}

//creates a server in the server log
function createServer(msg) {
    var guildValues = JSON.parse(msg);
    var guildName = guildValues.guildName;
    var serverContainer = document.createElement("div");
    serverContainer.className = "listClickable";
    var serverImage = document.createElement("img");
    serverImage.src = guildValues.iconURL;
    serverImage.setAttribute("width", "50px")
    serverImage.setAttribute("height", "auto");
    serverImage.className = "serverImage";
    var object = document.createElement("li");
    object.className = "listWord";
    //object.className = "listClickable"; // needs more descriptive name
    object.innerText += guildName;
    serverContainer.appendChild(serverImage);
    serverContainer.appendChild(object);
    ServerBar.appendChild(serverContainer);
    object.onclick = function () {
        selectServer(guildValues.guildID);
        changeGuildSelection(guildValues.guildID);
    };
}

function createDMButton() {

    var serverContainer = document.createElement("div");

    serverContainer.className = "listClickable"; // give a more descriptive name

    var serverImage = document.createElement("img");

    serverImage.setAttribute("width", "50px")
    serverImage.setAttribute("height", "auto");

    serverImage.className = "serverImage";

    var object = document.createElement("li");

    object.className = "listWord";
    object.innerText += "DMs";

    serverContainer.appendChild(serverImage);
    serverContainer.appendChild(object);
    ServerBar.appendChild(serverContainer);

    object.onclick = function () { selectServer("-255"); dmsOpen = true; };

}

// use to create a non Rich log
function createMessage(msg) {
    console.log("Message Recieved");
    var message = document.createElement("li");

    message.innerText += msg;
    messageLog.appendChild(message);
    messageLog.scrollBy(0, message.clientHeight);

}

// Used to add a Rich message to the log
function createRichMessage(msg) {

    var messageValue = JSON.parse(msg);
    if (messageValue.messageChannel == selectedChannel || messageValue.messageChannel == -5) {
        var message = document.createElement("li");
        message.className = "richMessage";
        messageLog.appendChild(message);
        var userIcon = document.createElementNS('http://www.w3.org/2000/svg', 'svg');
        var userIconImage = document.createElementNS('http://www.w3.org/2000/svg', 'image');
        var userIconImageMask = document.createElementNS('http://www.w3.org/2000/svg', 'mask');
        var uIIMaskCircle = document.createElementNS('http://www.w3.org/2000/svg', 'circle');

        uIIMaskCircle.setAttribute("r", 50);
        uIIMaskCircle.setAttribute("cx", 50);
        uIIMaskCircle.setAttribute("cy", 50);
        uIIMaskCircle.setAttribute("fill", "white");
        userIconImage.setAttribute("mask", "url(#mask1)");

        userIconImageMask.id = "mask1";
        userIconImageMask.className = "iconImageMask";

        userIconImageMask.appendChild(uIIMaskCircle);
        userIconImage.appendChild(userIconImageMask);
        var userName = document.createElement("a");
        var messageContents = document.createElement("p");
        userName.innerText = messageValue.AuthorName;
        userName.className = "userName";
        messageContents.innerText = messageValue.messageContents;
        var seperator = document.createElement("br");
        messageContents.appendChild(seperator);
        messageContents.className = "MessageContents";
        userIconImage.setAttribute("href", messageValue.AuthorIcon); 
        userIcon.setAttribute("class", "messageUserIcon");
        userIconImage.setAttribute("width", 50);
        userIconImage.setAttribute("height", 50);
        userIconImage.className = "messageIconImage";
        console.log(messageValue.attachments);
        if (messageValue.attachments != null) {
            for (var i = 0; i < messageValue.attachments.length; i++) {
                switch (messageValue.attachments[i].contentType.split("/")[0]) {
                    case "image":
                        console.log("found an image");
                        var image = document.createElement("img");
                        image.src = messageValue.attachments[i].url;
                        image.style.height = "200%";
                        image.style.maxHeight = "40vh";
                        image.className = "messageImage";
                        messageContents.appendChild(image);
                        break;
                    case "video":
                        console.log("found a video");
                        var video = document.createElement("video");
                        video.width = "500";
                        video.setAttribute("controls", true);
                        video.className = "messageVideo";
                        video.innerText = "HTML video not supported? Are you using fucking 95?";
                        var videoSource = document.createElement("source");
                        videoSource.src = messageValue.attachments[i].url;
                        messageContents.appendChild(video);
                        video.appendChild(videoSource);
                        break;
                    case "audio":
                        console.log("found audio");
                        var audioContainer = document.createElement("div"); // made for easier styling
                        audioContainer.className = "audioContainer";
                        var audio = document.createElement("audio");
                        audio.setAttribute("controls", true);
                        audio.className = "messageAudio";
                        audio.innerText = "HTML audio not supported? Are you using fucking 3.1?";
                        var audioSource = document.createElement("source");
                        audioSource.src = messageValue.attachments[i].url;
                        var audioLabel = document.createElement("p");
                        audioLabel.innerText = messageValue.attachments[i].fileName;
                        messageContents.appendChild(audioContainer);
                        audioContainer.appendChild(audioLabel);
                        audioContainer.appendChild(audio);
                        audio.appendChild(audioSource);
                        break;
                    default:
                        console.log("Got unexpected case of " + messageValue.attachments[i].contentType.split("/")[0]);
                        break
                }
            }
        }

        if (messageValue.embedlinks != null) {
            for (var i = 0; i < messageValue.embedlinks.length; i++) {
                switch (messageValue.embedtype[i]) {
                    case "Image":
                        console.log("found an image");
                        var image = document.createElement("img");
                        image.src = messageValue.embedlinks[i];
                        image.width = "350";
                        image.className = "messageImage";
                        messageContents.appendChild(image);
                        break;
                    case "Gifv":
                        console.log("found an image");
                        var image = document.createElement("img");
                        image.src = messageValue.embedlinks[i];
                        image.width = "350";
                        image.className = "messageImage";
                        messageContents.appendChild(image);
                        break;
                    case "Video":
                        /*
                        console.log("found an image");
                        var video = document.createElement("iframe");
                        video.width = "500";
                        video.setAttribute("controls", true);
                        video.className = "messageVideo";
                        video.src = messageValue.embedlinks[i];
                        messageContents.appendChild(video);
                        */
                        break;
                    default:
                        console.log("Got unexpected case of " + messageValue.embedtype[i]);
                        break
                }

            }

        }
        if (prevLoadedMessageUser != messageValue.AuthorName) {
            var userContainer = document.createElement("div");
            var postTime = document.createElement("p");
            postTime.className = "postTime";
            postTime.innerText = "posted on " + messageValue.CreationTime;
            userContainer.className = "userContainer";
            message.appendChild(userContainer);
            userContainer.appendChild(userIcon);
            userIcon.appendChild(userIconImage);
            userContainer.appendChild(userName);
            userContainer.appendChild(postTime);
        }
        message.appendChild(messageContents);
        console.log("scrolling by " + message.clientHeight + 50);
        messageLog.scrollBy(0, message.clientHeight + 50);
        prevLoadedMessageUser = messageValue.AuthorName;
    }
}

// used to create a user in the user box
function createUserBlock(msg) {

    var userValues = JSON.parse(msg);

    var userIcon = document.createElementNS('http://www.w3.org/2000/svg', 'svg');
    var userIconImage = document.createElementNS('http://www.w3.org/2000/svg', 'image');
    var userIconImageMask = document.createElementNS('http://www.w3.org/2000/svg', 'mask');
    var uIIMaskCircle = document.createElementNS('http://www.w3.org/2000/svg', 'circle');

    uIIMaskCircle.setAttribute("r", 40);
    uIIMaskCircle.setAttribute("cx", 40);
    uIIMaskCircle.setAttribute("cy", 40);
    uIIMaskCircle.setAttribute("fill", "white");
    userIconImage.setAttribute("mask", "url(#mask1)");
    userIconImage.setAttribute("href", userValues.IconURL);
    userIcon.setAttribute("class", "userIcon");

    userIconImageMask.id = "mask1";
    userIconImage.setAttribute("class", "userIconImage");

    userIconImageMask.appendChild(uIIMaskCircle);
    userIconImage.appendChild(userIconImageMask);

    var userName = document.createElement("a");

    userName.innerText = userValues.userName;
    userName.className = "userName";
    var userContainer = document.createElement("div");
    if (userValues.fromServer) {
        var highestPriority;
        if (userValues.roles != null) {
            highestPriority = userValues.roles[0];
            for (var i = 0; i < userValues.roles.length; i++) {
                if (userValues.roles[i].position > highestPriority.position) {
                    highestPriority = userValues.roles[i];
                }
            }
        }
        if (highestPriority != null) {
            if (highestPriority.color != "#000000") {
                console.log("setting color");
                userName.style.color = highestPriority.color;
            }
            if (highestPriority.displaySeperate) {
                if (document.getElementById("roleName " + highestPriority.position) != null) {

                    document.getElementById("roleName " + highestPriority.position).appendChild(userContainer);
                } else {
                    var roleNameThing = document.createElement("p");
                    roleNameThing.innerText = highestPriority.Name;
                    roleNameThing.className = "roleSeperator";
                    roleNameThing.id = "roleName " + highestPriority.position;
                    UserBar.insertBefore(roleNameThing, UserBar.firstChild);
                    roleNameThing.appendChild(userContainer);
                }
            } else {
                if (document.getElementById("uncategorized") == null) {
                    var roleNameThing = document.createElement("div");
                    roleNameThing.className = "roleSeperator";
                    roleNameThing.id = "uncategorized";
                    roleNameThing.innerText += "Online";
                    UserBar.appendChild(roleNameThing);
                    roleNameThing.appendChild(userContainer);
                } else {
                    document.getElementById("uncategorized").appendChild(userContainer);
                }
            }
        } else {
            if (document.getElementById("uncategorized") == null) {
                var roleNameThing = document.createElement("div");
                roleNameThing.id = "uncategorized";
                roleNameThing.innerText += "Online";
                UserBar.appendChild(roleNameThing);
                roleNameThing.appendChild(userContainer);
            } else {
                document.getElementById("uncategorized").appendChild(userContainer);
            }
        }
    } else {
        if (document.getElementById("uncategorized") == null) {
            var roleNameThing = document.createElement("div");
            roleNameThing.className = "roleSeperator";
            roleNameThing.id = "uncategorized";
            roleNameThing.innerText += "Registered";
            UserBar.appendChild(roleNameThing);
            roleNameThing.appendChild(userContainer);
        } else {
            document.getElementById("uncategorized").appendChild(userContainer);
        }
    }

    userContainer.className = "userBarContainer";
    userContainer.appendChild(userIcon);
    userIcon.appendChild(userIconImage);
    userContainer.appendChild(userName);
    userContainer.onclick = function () { selectUser(userValues.userName, userValues.userID, userContainer) };

}

function createCommandbuttons(commandValues) {
    var commandButton = document.createElement("button");
    commandButton.innerText = commandValues.commandName;
    commandButton.className = "commandButton";

    CommandWindow.appendChild(commandButton);
    commandButton.onclick = function () { selectCommand(commandValues) };
}

function deselectCommand() {
    while (commandBox.firstChild) {
        commandBox.removeChild(commandBox.lastChild);
    }
    changeGuildSelection = function (a) { };
    sendSocketMessage("commandRequest");

}

let changeGuildSelection = function (a) { };

let changeChannelSelection = function (a) { };

let changeUserSelection = function (a) { };

function selectCommand(commandValues) {

    while (commandBox.firstChild) {
        commandBox.removeChild(commandBox.lastChild);
    }
    var commandContainer = document.createElement("div");
    commandContainer.className = "commandContainer";
    commandBox.appendChild(commandContainer);
    var backButton = document.createElement("button");
    backButton.innerText = "Back";
    backButton.className = "commandBackButton";
    commandContainer.appendChild(backButton);

    backButton.onclick = function () { deselectCommand() };

    var commandNameHeader = document.createElement("h1");
    commandNameHeader.innerText = commandValues.commandName;
    commandNameHeader.className = "commandHeader";
    commandContainer.appendChild(commandNameHeader);

    var commandDescriptionElement = document.createElement("p");
    commandDescriptionElement.innerText = commandValues.commandDescription;
    commandContainer.appendChild(commandDescriptionElement);

    let commandForm = document.createElement("form");
    let submitBox = document.createElement("input");
    submitBox.innerText = "Send";
    submitBox.type = "submit";
    submitBox.className = "commandSubmit";
    let inputs = commandValues.commandName;
    for (let i = 0; i < commandValues.argumentCount; i++) {
        let argType = commandValues.arguments[i];
        switch (argType) {
            case "string":
                var InputBoxLabel = document.createElement("p");
                InputBoxLabel.innerText = commandValues.argumentDescriptions[i];
                commandForm.appendChild(InputBoxLabel);
                var stringInputBox = document.createElement("input");
                commandForm.appendChild(stringInputBox);

                inputs += " " + i;
                stringInputBox.id = i;
                break;
            case "ulong":
                var InputBoxLabel = document.createElement("p");
                InputBoxLabel.innerText = commandValues.argumentDescriptions[i];
                commandForm.appendChild(InputBoxLabel);
                var ulongInputBox = document.createElement("input");
                commandForm.appendChild(ulongInputBox);

                ulongInputBox.type = "number";

                inputs += " " + i;
                ulongInputBox.id = i;
                break;
            case "int":
                var InputBoxLabel = document.createElement("p");
                InputBoxLabel.innerText = commandValues.argumentDescriptions[i];
                commandForm.appendChild(InputBoxLabel);
                var intInputBox = document.createElement("input");

                intInputBox.type = "number";

                commandForm.appendChild(intInputBox);

                inputs += " " + i;
                intInputBox.id = i;
                break;
            case "file":
                var fileInputBox = document.createElement("input");

                fileInputBox.type = "file";

                commandForm.appendChild(fileInputBox);

                inputs += " " + i;
                fileInputBox.id = i;
                break;
            case "channel":
                var old = changeGuildSelection;

                var InputBoxLabel = document.createElement("p");
                InputBoxLabel.innerText = commandValues.argumentDescriptions[i];
                commandForm.appendChild(InputBoxLabel);
                var channelInputBox = document.createElement("input");
                channelInputBox.disabled = true;
                commandForm.appendChild(channelInputBox);

                changeChannelSelection = (j) => {
                    old.apply();
                    if (j != null) {
                        channelInputBox.value = j;
                    } else {
                        channelInputBox.value = "None Selected";
                    }
                };

                changeChannelSelection();
                inputs += " channel";
                break;
            case "guild":
                var old = changeGuildSelection;

                var InputBoxLabel = document.createElement("p");
                InputBoxLabel.innerText = commandValues.argumentDescriptions[i];
                commandForm.appendChild(InputBoxLabel);
                var guildInputBox = document.createElement("input");
                guildInputBox.disabled = true;
                commandForm.appendChild(guildInputBox);

                changeGuildSelection = (j) => {
                    old.apply();
                    if (j != null) {
                        guildInputBox.value = j;
                    } else {
                        guildInputBox.value = "None Selected";
                    }
                };

                changeGuildSelection();
                inputs += " guild";
                break;
            case "user":
                var old = changeUserSelection;

                var InputBoxLabel = document.createElement("p");
                InputBoxLabel.innerText = commandValues.argumentDescriptions[i];
                commandForm.appendChild(InputBoxLabel);

                var channelInputBox = document.createElement("input");
                channelInputBox.disabled = true;
                commandForm.appendChild(channelInputBox);

                changeUserSelection = (j) => {
                    old.apply();
                    if (j != null) {
                        channelInputBox.value = j;
                    } else {
                        channelInputBox.value = "None Selected";
                    }
                };
                changeUserSelection();

                inputs += " user";

                break;
        }
    }
    commandContainer.appendChild(commandForm);
    commandForm.appendChild(submitBox);
    commandForm.addEventListener("submit", (e) => {
        e.preventDefault();
        sendCommand(inputs.split(" "), e);
    });

}

function sendCommand(inputs) {
    console.log(inputs);
    var stringToSend = inputs[0];
    for (var i = 1; i < inputs.length; i++) {
        stringToSend += " ";
        switch (inputs[i]) {
            case "guild":
                stringToSend += selectedServer;
                break;
            case "channel":
                stringToSend += selectedChannel;
                break;
            case "user":
                stringToSend += selectedUser;
                break;
            case "file":
                inputs[i].files[0];
                break;
            default:
                stringToSend += document.getElementById(inputs[i]).value;
                break;
        }
    }
    console.log(stringToSend);
    sendSocketMessage(stringToSend);
    updateState();
    if (goBackToLogViewAfterCommand) {
        setToChatView();
    }
}

Element.prototype.insertChildAtIndex = function (child, index) {
    if (!index) index = 0
    if (index >= this.children.length) {
        this.appendChild(child)
    } else {
        this.insertBefore(child, this.children[index])
    }
}

function createChannelbutton(channelArray) {

        channelArray.sort(function (a, b) {
            return parseFloat(a.channelPosition) - parseFloat(b.channelPosition);
        });

        console.log(channelArray);

    for (let iter = 0; iter < channelArray.length; iter++) {

            let channelValues = channelArray[iter];

            let channelName = channelValues.channelName;

            let channelID = channelValues.channelID;

            console.log(channelName + " " + channelID + " " + iter);

            switch (channelValues.channelType) {
                case "text":
                    break;
                case "DM":
                    channelType = channelValues.channelType;
                    let dobject = document.createElement("li");
                    dobject.innerText += channelName;
                        ServerBar.appendChild(dobject);
                    dobject.className = "listClickable"; // needs more descriptive name
                    console.log("dobject" + channelID);
                    dobject.onclick = function () {
                        selectDMChannel(channelID, dobject)
                    };
                    continue;
                case "voice":
                    channelType = channelValues.channelType;
                    let vobject = document.createElement("li");
                    vobject.innerText += channelName;
                    let appendee = document.getElementById("cat5e" + channelValues.channelCategory);
                    appendee.appendChild(vobject);
                    vobject.className = "listClickable"; // needs more descriptive name
                    console.log("vobject" + channelID);
                    vobject.onclick = function () { console.log("vobj clicked" + channelID); selectVoiceChannel(channelID, vobject) };
                    console.log(vobject.onclick);
                    continue;
                case "group":
                    break;
                case "category":
                    channelType = channelValues.channelType;
                    let object = document.createElement("li");
                    object.className = "categoryListItem";
                    object.innerText += channelName;
                    object.id = "cat5e" + channelValues.channelCategory;
                    console.log(object.id);
                    ServerBar.appendChild(object);
                    //console.log("object" + channelID);
                    continue;
                    break;
                case "news":
                    break;
                case "announcmentThread":
                    break;
                case "publicThread":
                    break;
                case "privateThread":
                    break;
                case "stageVoice":
                    break;
                case "directory":
                    break;
                default:
                    continue;
                    break;
            }
            // defaults among the non default

            channelType = channelValues.channelType;
            let dobject = document.createElement("li");
            dobject.innerText += channelName;
            let appendee = document.getElementById("cat5e" + channelValues.channelCategory);
            if (appendee != null) {
                appendee.appendChild(dobject);
            } else {
                ServerBar.appendChild(dobject);
            }
            dobject.className = "listClickable"; // needs more descriptive name
            console.log("dobject" + channelID);
            dobject.onclick = function () {
                console.log("dobj clicked" + channelID);
                selectChannel(" ", channelID, dobject);
            };
        }
}

// a guild of -1 means that no guild is selected, plan accordingly
function selectServer(guildID) {
    // if the guild isn't -1...
    if (guildID != -1) {
        // ...select the server
        selectedServer = guildID

        // remove all the users in the userbar
        while (UserBar.firstChild) {
            UserBar.removeChild(UserBar.lastChild);
        }

        // send a user request for the guild, to repopulate the userbar
        sendSocketMessage("userRequest " + guildID);

        // Log the selection
        console.log("selected the server with the guildID of " + guildID);

        // delete all the server buttons, to make room for channel buttons
        while (ServerBar.firstChild) {
            ServerBar.removeChild(ServerBar.lastChild);
        }

        //create a back button
        var object = document.createElement("li");

        object.className = "listClickable"; // needs more descriptive name
        object.innerText += "Back";

        // append it to the serverbar
        ServerBar.appendChild(object);

        object.onclick = function () { selectServer(-1) };

        console.log("requesting channel from guild with id of: " + guildID);
        sendMessage("channelRequest " + guildID);


    } else {
        sendMessage("cancelRequest");

        while (UserBar.firstChild) {
            UserBar.removeChild(UserBar.lastChild);
        }

        sendSocketMessage("userRequest");

        selectedServer = -1; // clear the selected server
        // delete all children to make room for the guilds again
        while (ServerBar.firstChild) {
            ServerBar.removeChild(ServerBar.lastChild);
        }

        dmsOpen = false;
        createDMButton()

        sendMessage("guildRequest");

    }
}

function selectChannel(channelName, channelID, sender) {
    changeChannelSelection(channelID);
        console.log("normal channel w/ id of " + channelID);
        if (selectedChannelButton != null) {
            selectedChannelButton.className = "listClickable";
        }
        //sender.className = "listClickable_clicked";
        selectedChannelButton = sender;
        selectedChannel = channelID;
        while (messageLog.firstChild) {
            messageLog.removeChild(messageLog.lastChild);
    }
        sendSocketMessage("messageRequest " + selectedServer + " " + channelID);
}

function selectDMChannel(channelID, sender) {
    console.log("DM channel w/ id of " + channelID);
    if (selectedChannelButton != null) {
        selectedChannelButton.className = "listClickable";
    }
    sender.className = "listClickable_clicked";
    selectedChannelButton = sender;
    selectedChannel = channelID;
    while (messageLog.firstChild) {
        messageLog.removeChild(messageLog.lastChild);
    }
    sendSocketMessage("DMmessageRequest " + channelID);

}

function selectVoiceChannel(channelID, sender) {
    console.log(channelID);
    if (audioSocket != null) {
        if (audioSocket.readyState == WebSocket.OPEN) {
                audioSocket.close(1000, "Closing From Client");
            }
    }
    try {
        if (selectedChannelButton != null) {
            selectedChannelButton.className = "listClickable";
        }
        sender.className = "listClickable_clicked";
        selectedChannelButton = sender;

        audioSocket = new WebSocket(audioStreamUrl + "/" + channelID);

        channelListener.remove();
        var test = document.createElement("audio");
        test.src = audioStreamUrl + "/" + channelID;
        siteContents.appendChild(test);
        test.play();
        channelListener = test;
        selectedChannel = channelID;
        while (messageLog.firstChild) {
            messageLog.removeChild(messageLog.lastChild);
        }
        sendSocketMessage("messageRequest " + selectedServer + " " + channelID);
    } catch(e) {
        selectedChannel = channelID;
        while (messageLog.firstChild) {
            messageLog.removeChild(messageLog.lastChild);
        }
        sendSocketMessage("messageRequest " + selectedServer + " " + channelID);
    }
}

function selectUser(userName, userID, element) {

    changeUserSelection(userName);
    selectedUser = userID;
    var confirmationPopup = document.createElement("p");
    confirmationPopup.innerText = "Selected User!";
    confirmationPopup.className = "confirmationPopup";
    console.log((element.getBoundingClientRect().left + (element.style.width / 2)) - (confirmationPopup.style.width / 2));
    confirmationPopup.style.left = ((element.getBoundingClientRect().left + (element.style.width / 2)) - (confirmationPopup.style.width / 2)) + "px";
    console.log((element.getBoundingClientRect().top - confirmationPopup.style.height) + "px");
    confirmationPopup.style.top = (element.getBoundingClientRect().top - confirmationPopup.style.height) + "px";
    siteContents.appendChild(confirmationPopup);
    setTimeout(function () {
        confirmationPopup.remove();
        }, 500);
 
}

// Run whenever you do anything with connection states will update buttons
function updateState() {

    if (!socket) {
        disable();
    } else {
        switch (socket.readyState) {
            case WebSocket.CLOSED:
                // don't allow interaction
                document.getElementById("connectStatus").innerHTML = "Status: Disconnected";
                document.getElementById("connectButton").className = "connectButtonDC";
                document.getElementById("connectButton").innerText = "Connect";
                selectedChannel = -1;
                selectedServer = -1;
                selectedUser = -1;
                connected = false;
                safeToToggle = true;
                break;
            case WebSocket.CLOSING:
                // don't allow interaction
                connected = false; // variable is set as early as possible to dissuade sending packets when disconnecting
                selectedChannel = -1;
                selectedServer = -1;
                selectedUser = -1;
                prevLoadedMessageUser = "";
                document.getElementById("connectStatus").innerHTML = "Status: Disconnecting";
                document.getElementById("connectButton").className = "connectButtonDC";
                document.getElementById("connectButton").innerText = "Connect";
                break;
            case WebSocket.CONNECTING:
                // don't allow interaction, prep work
                document.getElementById("connectStatus").innerText = "Status: Connecting...";
                document.getElementById("connectButton").className = "connectButtonConnecting";
                document.getElementById("connectButton").innerText = "...";
                safeToToggle = false;
                connected = false;

                break;
            case WebSocket.OPEN:
                // allow interaction
                document.getElementById("connectStatus").innerText = "Status: Connected";
                document.getElementById("connectButton").className = "connectButtonConnected";
                document.getElementById("connectButton").innerText = "Disconnect";
                safeToToggle = true;
                connected = true;
                safeToToggle = true;
                break;
            default:
                // unknown state
                break;
        }
    }
}

function sendMessage(string) {
    if (string == null) {
        if (connected) {
            if (selectedChannel != -1 && selectedServer != -1) {
                if (canSendMessages) {
                    if (!dmsOpen) {
                        sendSocketMessage("talk " + selectedChannel + " " + messageInput.value);



                    } else {
                        sendSocketMessage("dm " + selectedChannel + " " + messageInput.value);

                    }
                }
            } else {
                console.log(messageInput);
                console.log("We're attempting to send " + messageInput.value + " to the server");
                sendSocketMessage(messageInput.value);
            }
        } else {
            console.log("You are not connected to the server, please connect to the server before sending a message.");
        }
        messageInput.value = "";
    } else {
        console.log("sent message " + string);
        sendSocketMessage(string);
    }
}