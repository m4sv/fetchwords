import React from 'react';
import HamburgerMenu from "./HamburgerMenu.js"
import ScoreBoard from "./ScoreBoard.js"
import HintPopup from "./HintPopup.js"

class Header extends React.Component {

    render() {
        return (<div id='header'>
            <button className="hamburger hamburger--stand" type="button">
                <span className="hamburger-box">
                    <span className="hamburger-inner"></span>
                </span>
            </button>

            <div id="seedBox" style={{display:"none"}}>
                <button id="newBoard">Go</button>
                <input type="text" id="seed" placeholder="seed" size="8" title="Board Seed" />
            </div>

            <HamburgerMenu />
            <ScoreBoard redScore="4" yellowScore="7" blackScore="1" blueScore="8" />
        </div>);
    }
}
export default Header;