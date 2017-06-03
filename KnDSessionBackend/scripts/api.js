function createSession(newBoardSeed, newBoardCardLayout){
    var searchParams = {
        boardSeed : newBoardSeed,
        boardCardLayout : newBoardCardLayout
    };
    $.post('http://localhost:55703/Session/CreateSession', searchParams)
    .done(function(data){
        alert("SESSSSSSSSION");
    });
}