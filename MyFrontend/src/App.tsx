import { useState } from 'react'

// Character stats
interface CharacterStats {
    hp: number;
    sp: number;
    gold: number;
}

export default function App() {
    // stats
    const [hp, setHp] = useState<number>(100);
    const [sp, setSp] = useState<number>(100);
    const [gold, setGold] = useState<number>(0);

    // Function to update stats via backend
    const updateEvent = () => {

        // creates stat object
        const currentStats: CharacterStats = {
            hp: hp,
            sp: sp,
            gold: gold
        };

        fetch('http://localhost:5170/api/quest', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json'
            },
            body: JSON.stringify(currentStats)
        })
        .then((response) => {
            return response.json()
        })
        .then((data: CharacterStats) => {
            setHp(data.hp);
            setSp(data.sp);
            setGold(data.gold);
        })
    }

    // Returns web page
    return (
        <div>
            <h1>ADVENTURE PAGE</h1>
            <h2>Health: {hp}</h2>
            <h2>Stamina: {sp}</h2>
            <h2>Gold: {gold}</h2>
            <button onClick={updateEvent}>Explore</button>
        </div>
    )
}