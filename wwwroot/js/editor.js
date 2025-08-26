let editor;

window.createToastEditor = () => {
  editor = new toastui.Editor({
    el: document.querySelector("#editor"),
    height: "auto",
    initialEditType: "wysiwyg",
    hideModeSwitch: true,

    toolbarItems: [
      ["heading", "bold", "italic"],
      ["image", "codeblock"],
    ],
  });
};

window.getEditorContent = () => {
  return editor.getHTML();
};

window.setEditorContent = (content) => {
  editor.setMarkdown(content || "");
};
