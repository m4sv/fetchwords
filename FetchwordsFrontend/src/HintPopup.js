import React from 'react';

class HintPopup extends React.Component {
    render() {
        return (<div id="hintPopup" className="fetchMasterHint" style={{display: "none"}}>
            <span id="hintNumber"></span><input id="hintNumberValue" type="number" />
            <span id="hintText"></span><input id="hintTextValue" type="text" />
        </div>);
    }
}
export default HintPopup;