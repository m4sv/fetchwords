import React from 'react';

class HamburgerMenu extends React.Component {
    render() {
        return (<div id="menu">
            <button className="menuButton" id="spymaster" onClick="spyMaster()">I AM SPYMASTER</button>
            <input className="menuCheck" type="checkbox" id="confirm" />
            <span className="menuText" id="confirmText">Confirm My Selection</span>
            <br />
            <input className="menuCheck" type="checkbox" id="lightTheme" />
            <span className="menuText" id="lightThemeText">Light Theme</span>
            <br /><br />
            <button className="menuButton" id="showWelcome" onClick="showWelcomeScreen()">Create/Join Session</button>
            <br />
            <button className="menuButton" id="showJoinURL" onClick="showInviteFriendsScreen(); showWelcomeScreen();">Show Join URL</button>
            <button className="menuButton" id="createNewBoard" onClick="generateNewGameBoard()">New Board</button>
        </div>);
    }
}
export default HamburgerMenu;