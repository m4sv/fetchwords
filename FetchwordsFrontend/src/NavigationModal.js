import React from 'react';

class NavigationModal extends React.Component {

    render() {
        return (<div className="popUpModal" id="navigationMenu" style={{display: this.props.displayNavigation}}>
            <div id="welcomeScreen">
            <h1>Fetch Words!</h1>
            <div id="welcomeButtons">
                <div className="drawer" style={{left: "10px"}}>
                <h3>Create a New Game</h3>
                <div className="drawerText">
                    <p>A join URL and Session Id will be created. <br /><br />
                    Share the URL or the Session Id number to invite your friends to play!</p>
                </div>
                <button onClick="createNewGameSession()" className="sessionButton">CREATE</button>
                </div>
                <div className="drawer" style={{"margin-left": "27.675vw"}} >
                <h3>Join a Game in Progress</h3>
                <div className="drawerText">
                    <p>Type a valid Session Id into the blank to join a game.</p>
                    <input id="txtSessionId" placeholder="Session Id" maxlength="6" title="Session Id" />
                </div>
                <button onClick="joinGameSession()" className="sessionButton" style={{'margin-left': "auto", 'margin-right': "auto"}} >
                    JOIN
                </button>
                </div>
                <div className="drawer" id="inviteFriendsScreen" style={{"width": "60vw", 'margin-left': "10vw", display: this.props.displayInvites}}>
                <h3>Invite others to play!</h3>
                <div className="drawerText">
                    <p>Give them this Session Id: </p>
                    <p><b><i><span id="sessionIDText">No session ID found</span></i></b></p>
                    <p>or share this URL:</p>
                    <div className="shareUrlText">
                    <span id="inviteURL"></span>
                    </div>
                    <button id="copyURLBtn" className="sessionButton" style={{"margin-left":"auto", "margin-right":"auto"}} data-clipboard-target="#inviteURL">
                        Copy URL
                    </button>
                    <p><small>All sessions self-destruct after one hour of inactivity.</small></p>
                </div>
                <button className="sessionButton" onClick="closeMenu()" style={{"margin-left": "auto", "margin-right": "auto"}} >PLAY</button>
                </div>
        
                <div className="drawer" style= {{right: "10px"}} >
                <h3>Play in Manual Mode</h3>
                <div className="drawerText">
                    <p>Manual Mode removes calls to the server to share a game session. <br /><br />
                    Fields will no longer be automatically selected when other people click. <br /><br />
                    Choose this mode if you want to play offline.</p>
                </div>
                <button onClick="manualMode()" className="sessionButton">PLAY</button>
                </div>
            </div>
            </div>
            <button className="closeModalButton" onClick="hideWelcomeModal()">X</button>
        </div>);
    }
}
export default NavigationModal;