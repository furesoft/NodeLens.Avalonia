<?xml version="1.0" encoding="utf-8"?>
<model formatVersion="1" id="c742dfea-a53c-4473-a0ef-0c32ced425c3" name="HTTPFlow.VariableHeader">
  <nodes>
    <node id="25187762-2a46-40a4-80ba-3fd1f7bcb364" concept="Editor.Notation">
      <properties>
        <conceptKey>HTTPFlow.VariableHeader</conceptKey>
        <variant>default</variant>
      </properties>
      <children role="root">
            <node id="72b5e775-10b8-4384-bb9a-0377dea46893" concept="Editor.Line">
              <children role="cells">
                        <node id="09ee3ce4-22a5-4da8-baa7-55400eaa16a5" concept="Editor.Property">
                          <properties>
                            <slot>name</slot>
                          </properties>
                        </node>
                        <node id="e0a6d5ff-ee50-4f0b-9039-3815b0666c3d" concept="Editor.Punct">
                          <properties>
                            <text>:</text>
                          </properties>
                        </node>
                        <node id="1969f80f-a3bf-4ba4-99da-7b7fe6afcf53" concept="Editor.Space" />
                        <node id="bd80caa7-1ac3-4958-b5b1-b351a34a60a4" concept="Editor.Property">
                          <properties>
                            <slot>prefix</slot>
                          </properties>
                        </node>
                        <node id="61557495-6483-4a56-9f8a-f7c60b056b99" concept="Editor.Punct">
                          <properties>
                            <text>{</text>
                          </properties>
                        </node>
                        <node id="042c321d-c3c7-4d7d-897b-db01b1a32c74" concept="Editor.Reference">
                          <properties>
                            <slot>variable</slot>
                          </properties>
                        </node>
                        <node id="fb093034-6db8-402b-93a6-0d8c0a38d026" concept="Editor.Punct">
                          <properties>
                            <text>}</text>
                          </properties>
                        </node>
              </children>
            </node>
      </children>
    </node>
  </nodes>
</model>
