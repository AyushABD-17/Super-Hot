mergeInto(LibraryManager.library, {

  SubmitScoreJS: function (namePtr, score) {
    console.log("🟡 JS Bridge called");
    const name = UTF8ToString(namePtr);
    console.log("Name:", name, "Score:", score);

    if (window.SubmitScore) {
      window.SubmitScore(name, score);
    } else {
      console.error("❌ window.SubmitScore not found");
    }
  },

  GetLeaderboardJS: function () {
    console.log("🟢 GetLeaderboardJS called");

    if (window.GetLeaderboard) {
      window.GetLeaderboard();
    } else {
      console.error("❌ window.GetLeaderboard not found");
    }
  }

});
