import React from 'react';
import words from './data.json';

class GameBoard extends React.Component {

    // generateBoard(){
    //     const boardSize = 25;
    //     let trs = [];
    //     for (let i = 0; i < boardSize; i++) {
    //         if (!trs[i % 5]) {
    //             trs[i % 5] = "";
    //         }
    //         let randomNumber = Math.floor(Math.random() * sessionData.length);
    //         let word = sessionData[randomNumber];
    //         removeItem(sessionData, randomNumber);
    //         wordsSelected.push(word);
    //         trs[i % 5] += "<div class=\"word\" id=\'" + i + "\' onclick=\"clicked(\'" + i + "\')\"><div>" + word + "</div></div>";
    //     }
    //     for (let i = 0; i < trs.length; i++) {
    //         document.getElementById("board").innerHTML += '<div class="row">' + trs[i] + '</div>'
    //     }
    //     //create teams
    //     for (let i = 0; i < 8; i++) {
    //         teams.push(COLOR_RED);
    //         teams.push(COLOR_BLUE);
    //     }
    //     // one extra for one of the teams
    //     if (Math.floor(Math.random() * data.length) % 2 === 0) {
    //         teams.push(COLOR_RED);
    //         $('#board').addClass('redStarts').removeClass('blueStarts');
    //     } else {
    //         teams.push(COLOR_BLUE);
    //         $('#board').addClass('blueStarts').removeClass('redStarts');
    //     }
    //     // add neturals 
    //     for (let i = 0; i < 7; i++) {
    //         teams.push(COLOR_YELLOW);
    //     }
    //     // push the assasin
    //     teams.push(COLOR_BLACK)
    //     //shuffle teams
    //     shuffle(teams);
    //     updateScore();
    // }

    render() {
        console.log(words);
        return (<div id="board"></div>);
    }
}
export default GameBoard;