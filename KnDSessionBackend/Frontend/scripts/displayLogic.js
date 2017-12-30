function hideWelcomeModal() {
    $('#navigationMenu').fadeOut(500);
    setTimeout(() => {
        $('.modalOverlay').hide();
        $('#inviteFriendsScreen').siblings(".drawer").show();
        $('#inviteFriendsScreen').hide();
    }, 600);
}

function showWelcomeScreen() {
    $('.modalOverlay').show();
    $('#navigationMenu').fadeIn(500);
    $('.hamburger').removeClass('is-active');
    $('#menu').fadeOut(500);
    menuIsOpen = false;
}

function closeMenu(){
    hideWelcomeModal();
}

function showInviteFriendsScreen() {
    $('#inviteFriendsScreen').siblings(".drawer").fadeOut(200);
    $('#inviteFriendsScreen').fadeIn(200);
}

$('.modalOverlay').click(function(){
    if(menuIsOpen) {
        $('.modalOverlay').hide();
        $('.hamburger').click();
    }
});

$('.hamburger').click(function(){
	if(menuIsOpen) {
		$('.hamburger').removeClass('is-active');
		$('#menu').fadeOut(500);
		$('.modalOverlay').hide();
		menuIsOpen = false;
	}
	else{
        $('#navigationMenu').fadeOut(500);
		$('.hamburger').addClass('is-active');
		$('#menu').fadeIn(500);
		$('.modalOverlay').show();
		menuIsOpen = true;
	}
});

function joinGameSession(){
	session = $('#txtSessionId').val();
    location.hash = createHashString();
	getSessionUpdateLoop();
	closeMenu();
};


function toggleLoadingOverlay(){
    $('.loadingModalOverlay').toggle()
    $('#loadingModal').toggle();
}

function hideLoadingOverlay(){
    $('.loadingModalOverlay').hide();
    $('#loadingModal').hide();
}

function showLoadingOverlay(){
    $('.loadingModalOverlay').show();
    $('#loadingModal').show();
}