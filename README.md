   # ComBot Server
## A simple to use variety bot, ready for server use

### Getting Started

1. Add a token to the ```Secrets.json``` file.
 - **Hash your password with sha256 before putting it in the parameter**
2. Configure the ```Password Hash``` & ```username``` properties
3. Build via the sln 

### Features

#### Interactive web view
  Combot can be accessed via a website with a configurable port, with an easy to use interface for the average user
#### Commands
Commands have been reworked to auto detect, and run with minimal effort
 ##### Adding / Removing Commands
 
  To add a command simply:
  1. Create a new class, and inherit from ```Command```
  2. Override the required functions
  3. Provide functionality

  Removing a command is even easier, Just delete the class, or stop inheriting from ```Command```  

##### Available Commands
| Command     | Args | Description                                  | Aliases                           |
| :--         | :--: |             :--                              |      --:                          |
|splash       |0     | Shows the splash                             |showsplash                         |
|help         |0     |Shows the available commands                  |?                                  |
|beeptoggle   |0     |Toggles notifications on message get          |togglebeep, togglebeeponmessage, bt|
|exit         |0     |Exits the program                             |quit, bye, goodbye, stop           |
|talk         |2     |Talks in a specified channel                  |speak                              |


#### Contact us!

Have a question? Found a bug? Have a suggestion?

Contact us at  
> dogzwow@gmail.com 
> dooblewooble148@gmail.com 