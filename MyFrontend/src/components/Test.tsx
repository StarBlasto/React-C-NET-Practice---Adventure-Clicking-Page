import { useState } from 'react';

interface diceValue {
    num: number;
}

export default function RollDice() {

    const [dice, diceSet] = useState<number>(0);

    function rollDice() {
        fetch('http://localhost:5170/Roll', {
            method: 'POST'
        })
        .then((response) => {
            return response.json();
        })
        .then((data: diceValue) => {
            diceSet(data.num);
        })
    }

    return (
        <div>
            <h1>Dice Roller</h1>
            <p>Number Rolled: {dice}</p>
            <button onClick={rollDice}>Roll</button>
        </div>
    )
}