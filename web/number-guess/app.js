const form = document.getElementById("guess-form");
const guessInput = document.getElementById("guess");
const info = document.getElementById("info");

function randomNumber(min, max) {
    return Math.floor(Math.random() * (max - min)) + min;
}

const numberToGuess = randomNumber(1, 101);
let trys = 0;
let isGuessed = false;
// console.log("Number to guess:", numberToGuess);

function handleSubmit(event) {
    event.preventDefault();
        
    if (trys <= 9 && isGuessed === false) {
        if (guessInput.value > 0 && guessInput.value < 101) {
            if (guessInput.value == numberToGuess) {
                console.log("Congratulations! You guessed the number!");
                info.innerHTML = 
                    `<div class="alert alert-success" role="alert">
                        Congratulations! You guessed the number!
                    </div>`;
                isGuessed = true;
            } else if (guessInput.value > numberToGuess) {
                console.log("Too high! Try again.");
                info.innerHTML = 
                    `<div class="alert alert-warning" role="alert">
                        Too high! Try again.!
                    </div>`;
            } else if (guessInput.value < numberToGuess) {
                console.log("Too low! Try again.");
                info.innerHTML = 
                    `<div class="alert alert-warning" role="alert">
                        Too low! Try again.
                    </div>`;
            }
        }
        else{
            console.log("Please enter a number between 1 and 100.");
            info.innerHTML = 
                `<div class="alert alert-warning" role="alert">
                    Please enter a number between 1 and 100.
                </div>`;
        }
    }else{
        if (isGuessed === true){
            console.log("Congratulations! You guessed the number!");
            info.innerHTML = 
                `<div class="alert alert-success" role="alert">
                    Congratulations! You guessed the number!
                </div>`;
        }else{
            console.log("You have no tries left! The number was " + numberToGuess);
            info.innerHTML = 
                `<div class="alert alert-warning" role="alert">
                    You have no tries left! The number was ${numberToGuess}.
                </div>`;
        }
    }
    
    setTimeout(function(){
        info.innerHTML = "";
    }, 1500)
        
    if (isGuessed === false) {
        trys += 1;
    }
    console.log("Guess:", guessInput.value, "Trie Nr:", trys);
}

form.addEventListener("submit", handleSubmit);
